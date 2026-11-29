namespace EntityFrameworkCore.Models
{
    public class IdempotentRequest
    {
        public string Id { get; set; } = string.Empty; // Idempotency-Key (GUID / unique string)

        public string Path { get; set; } = string.Empty; // e.g. /api/orders

        public int StatusCode { get; set; } // e.g. 201

        public string ResponseBody { get; set; } = string.Empty; // Cached JSON response

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
