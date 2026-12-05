using DI_Tutorial;
using DI_Tutorial.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register MVC Controllers so StudentsController can use Constructor Injection via DI.
builder.Services.AddControllers();

// Dependency Injection (DI) Container Registrations (Scoped = one instance per HTTP request):
// - AddScoped<IEmailService, EmailService>() -> Tells DI Container how to create EmailService.
//   Without this registration, DI Container won't know how to provide IEmailService to StudentService.
// - AddScoped<IStudentService, StudentService>() -> Tells DI Container how to create StudentService
//   (and DI automatically injects IEmailService into StudentService's constructor).
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map Controller endpoints (e.g., /api/controller/students).
app.MapControllers();

// Map student Minimal API endpoints (e.g., /api/students).
app.MapStudentEndpoints();

// Start the web application and begin listening for incoming requests.
app.Run();



