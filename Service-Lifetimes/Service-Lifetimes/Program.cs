using Service_Lifetimes;
using Service_Lifetimes.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Uncomment one registration at a time to test each DI service lifetime via GET /getGuid:
//builder.Services.AddSingleton<IMyService, MyService>(); // Gets the same GUID across all requests, even in different browsers
builder.Services.AddScoped<IMyService, MyService>(); // Gets the same GUID within one request; refresh or use 2 browsers to see different GUIDs
//builder.Services.AddTransient<IMyService, MyService>(); // Will get 2 different GUIDs even within the same request


/*
 * Singleton: Created only once.
 *   One instance for the entire application.
 *   Used for configuration, logging, and caching.
 *
 * Scoped: Created once per HTTP request.
 *   One instance per request/session.
 *   Used for business services or EF Core DbContext.
 *
 * Transient: Created every time it is requested.
 *   Used for lightweight helper classes
 *   and stateless utility services.
 */

/* Additional DI Lifetime Notes:
 * - Singleton: Created on the first request and reused for the entire lifetime of the application
 *   until the app restarts. Avoid injecting Scoped services into a Singleton (Captive Dependency bug).
 * - Scoped: Created once per HTTP request (scope). Within the same request, service1 and service2
 *   share the same GUID; refreshing or using another browser creates a new scope with a new GUID.
 * - Transient: Created every single time the service is requested from the DI container.
 *   Even within a single HTTP request, service1 and service2 get different GUIDs.
 */


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map the /getGuid endpoint defined in LifetimeEndpoints.cs
app.MapLifeTimeEndpoint();

app.Run();


