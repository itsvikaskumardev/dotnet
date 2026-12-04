using DI_Tutorial;
using DI_Tutorial.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Dependency Injection (DI): Register IStudentService with a Scoped lifetime
// so a new StudentService instance is created once per HTTP request.
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map student Minimal API endpoints.
app.MapStudentEndpoints();

// Start the web application and begin listening for incoming requests.
app.Run();



