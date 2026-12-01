using System.Text.Json;
using EntityFrameworkCore.Data;
using EntityFrameworkCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.Filters
{
    public class IdempotencyFilter : IEndpointFilter
    {
        private readonly ApplicationDbContext _db;

        public IdempotencyFilter(ApplicationDbContext db)
        {
            _db = db;
        }

        public async ValueTask<object?> InvokeAsync(
            EndpointFilterInvocationContext context,
            EndpointFilterDelegate next)
        {
            var httpContext = context.HttpContext;

            // 1. Check if "Idempotency-Key" header exists
            if (!httpContext.Request.Headers.TryGetValue("Idempotency-Key", out var rawKey) ||
                string.IsNullOrWhiteSpace(rawKey))
            {
                // Agar client ne Idempotency-Key nahi bheji, normal execution hone do
                return await next(context);
            }

            var idempotencyKey = rawKey.ToString().Trim();

            // 2. Check if this key was already processed
            var existingRecord = await _db.IdempotentRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == idempotencyKey);

            if (existingRecord != null)
            {
                // Cache HIT: Wahi purana response return karo (No duplicate DB insert)
                httpContext.Response.Headers["X-Cache-Lookup"] = "HIT";
                httpContext.Response.Headers["X-Idempotency-Key"] = idempotencyKey;
                httpContext.Response.Headers["Access-Control-Expose-Headers"] = "X-Cache-Lookup, X-Idempotency-Key";

                return Results.Content(
                    content: existingRecord.ResponseBody,
                    contentType: "application/json",
                    statusCode: existingRecord.StatusCode);
            }

            // 3. Cache MISS: Pehli baar request aayi hai, endpoint execute karo
            var result = await next(context);

            // 4. Successful response ko database me cache karo
            if (result is IStatusCodeHttpResult statusResult && statusResult.StatusCode is int statusCode)
            {
                object? responseValue = result switch
                {
                    IValueHttpResult valueResult => valueResult.Value,
                    _ => null
                };

                var responseJson = responseValue != null
                    ? JsonSerializer.Serialize(responseValue)
                    : string.Empty;

                var record = new IdempotentRequest
                {
                    Id = idempotencyKey,
                    Path = httpContext.Request.Path,
                    StatusCode = statusCode,
                    ResponseBody = responseJson,
                    CreatedAt = DateTime.UtcNow
                };

                _db.IdempotentRequests.Add(record);
                await _db.SaveChangesAsync();

                httpContext.Response.Headers["X-Cache-Lookup"] = "MISS";
                httpContext.Response.Headers["X-Idempotency-Key"] = idempotencyKey;
                httpContext.Response.Headers["Access-Control-Expose-Headers"] = "X-Cache-Lookup, X-Idempotency-Key";
            }

            return result;
        }
    }
}
