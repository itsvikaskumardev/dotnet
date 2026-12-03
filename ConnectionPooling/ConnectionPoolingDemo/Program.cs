
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// 1. CONFIGURATION
// ==================================================

var configuration = builder.Configuration;

var poolSize = 20;

var poolSizeEnvironmentVariable =
    Environment.GetEnvironmentVariable("POOL_SIZE");

if (int.TryParse(
    poolSizeEnvironmentVariable,
    out var configuredPoolSize) &&
    configuredPoolSize > 0)
{
    poolSize = configuredPoolSize;
}

// ==================================================
// 2. CONNECTION STRINGS
// ==================================================

var noPoolConnectionString =
    configuration.GetConnectionString("NoPool")
    ?? throw new InvalidOperationException(
        "NoPool connection string is missing.");

var poolConnectionString =
    configuration.GetConnectionString("Pool")
    ?? throw new InvalidOperationException(
        "Pool connection string is missing.");

var defaultConnectionString =
    configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Default connection string is missing.");

// Override pool size from environment variable.

var poolConnectionStringBuilder =
    new NpgsqlConnectionStringBuilder(poolConnectionString)
    {
        Pooling = true,
        MaximumPoolSize = poolSize
    };

poolConnectionString =
    poolConnectionStringBuilder.ConnectionString;

// ==================================================
// 3. REGISTER DATABASE DATA SOURCES
// ==================================================

// NO POOL
builder.Services.AddKeyedSingleton<NpgsqlDataSource>(
    "nopool",
    (_, _) => NpgsqlDataSource.Create(
        noPoolConnectionString));

// CONNECTION POOL
builder.Services.AddKeyedSingleton<NpgsqlDataSource>(
    "pool",
    (_, _) => NpgsqlDataSource.Create(
        poolConnectionString));

// DEFAULT POOL
builder.Services.AddKeyedSingleton<NpgsqlDataSource>(
    "default",
    (_, _) => NpgsqlDataSource.Create(
        defaultConnectionString));

// ==================================================
// 4. BUILD APPLICATION
// ==================================================

var app = builder.Build();

// ==================================================
// 5. HEALTH CHECK
// ==================================================

app.MapGet("/healthz", () =>
{
    return Results.Ok("ok");
});

// ==================================================
// 6. NO POOL ENDPOINT
// ==================================================

app.MapGet("/nopool", async (
    IServiceProvider services,
    CancellationToken cancellationToken) =>
{
    var dataSource =
        services.GetRequiredKeyedService<NpgsqlDataSource>(
            "nopool");

    return await ExecuteQuery(
        dataSource,
        cancellationToken);
});

// ==================================================
// 7. POOL ENDPOINT
// ==================================================

app.MapGet("/pool", async (
    IServiceProvider services,
    CancellationToken cancellationToken) =>
{
    var dataSource =
        services.GetRequiredKeyedService<NpgsqlDataSource>(
            "pool");

    return await ExecuteQuery(
        dataSource,
        cancellationToken);
});

// ==================================================
// 8. DEFAULT POOL ENDPOINT
// ==================================================

app.MapGet("/default", async (
    IServiceProvider services,
    CancellationToken cancellationToken) =>
{
    var dataSource =
        services.GetRequiredKeyedService<NpgsqlDataSource>(
            "default");

    return await ExecuteQuery(
        dataSource,
        cancellationToken);
});

// ==================================================
// 9. APPLICATION STARTUP INFORMATION
// ==================================================

app.Lifetime.ApplicationStarted.Register(() =>
{
    app.Logger.LogInformation(
        "Connection Pooling Demo started.");

    app.Logger.LogInformation(
        "Listening on http://localhost:8080");

    app.Logger.LogInformation(
        "Pool size: {PoolSize}",
        poolSize);

    app.Logger.LogInformation(
        "GET /pool    - Connection pooling enabled");

    app.Logger.LogInformation(
        "GET /nopool  - Connection pooling disabled");

    app.Logger.LogInformation(
        "GET /default - Npgsql default pooling");

    app.Logger.LogInformation(
        "GET /healthz - Health check");
});

// ==================================================
// 10. START SERVER
// ==================================================

app.Run("http://0.0.0.0:8080");

// ==================================================
// 11. SHARED QUERY HANDLER
// ==================================================

static async Task<IResult> ExecuteQuery(
    NpgsqlDataSource dataSource,
    CancellationToken cancellationToken)
{
    try
    {
        // Acquire database connection.
        await using var connection =
            await dataSource.OpenConnectionAsync(
                cancellationToken);

        // Create SQL command.
        await using var command =
            new NpgsqlCommand(
                "SELECT 1",
                connection);

        // Execute SQL query.
        var result =
            await command.ExecuteScalarAsync(
                cancellationToken);

        // Return JSON response.
        return Results.Ok(new
        {
            result = Convert.ToInt32(result)
        });
    }
    catch (OperationCanceledException)
        when (cancellationToken.IsCancellationRequested)
    {
        return Results.Empty;
    }
    catch (Exception)
    {
        return Results.Problem(
            title: "Database query failed",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}
