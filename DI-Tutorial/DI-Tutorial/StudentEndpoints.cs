using DI_Tutorial.Services;

namespace DI_Tutorial
{
    // Extension methods to register Minimal API endpoints for student operations.
    public static class StudentEndpoints
    {
        public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
        {
            // Group all student-related routes under /api/students.
            var group = app.MapGroup("/api/students").WithTags("Students");

            // ASP.NET Core automatically resolves IStudentService from the DI container
            // and injects it into each endpoint handler per HTTP request (Scoped lifetime).
            group.MapGet("/", (IStudentService studentService) =>
            {
                return Results.Ok(new
                {
                    Name = studentService.GetStudentName(),
                    Age = studentService.GetStudentAge()
                });
            })
            .WithName("GetStudentInfo");

            group.MapGet("/name", (IStudentService studentService) =>
            {
                return Results.Ok(studentService.GetStudentName());
            })
            .WithName("GetStudentName");

            group.MapGet("/age", (IStudentService studentService) =>
            {
                return Results.Ok(studentService.GetStudentAge());
            })
            .WithName("GetStudentAge");

            // MINIMAL API WITH DI (Nested Constructor Injection):
            // 1. DI Container injects IStudentService into this endpoint parameter.
            // 2. DI Container also injects IEmailService into StudentService's constructor.
            // Flow: POST /api/students/register -> StudentService -> EmailService.SendEmail()
            group.MapPost("/register", (IStudentService studentService) =>
            {
                string result = studentService.RegisterStudent();

                return Results.Ok(new
                {
                    Approach = "Minimal API With DI (StudentService + EmailService via DI)",
                    Message = result
                });
            })
            .WithName("RegisterStudentWithDI");



            //---------------------------------------------------------------------------------

            // WITHOUT DI (Tightly Coupled Example):
            // 1. Manual instantiation: We create 'new StudentServiceWithoutDI()' directly inside the endpoint,
            //    and StudentServiceWithoutDI manually creates 'new EmailService()' inside its constructor.
            // 2. Tight coupling: Both the endpoint and service depend on concrete classes instead of interfaces.
            // 3. Hard to swap or test: Changing to a different implementation (e.g., MockEmailService)
            //    requires editing the code directly rather than changing registration in Program.cs.
            // 4. No container lifetime management: The DI container does not manage Scoped, Transient,
            //    or Singleton lifetimes or automatic disposal (IDisposable) for these instances.
            group.MapGet("/without-di", () =>
            {
                // Manually creating the dependency instead of letting the DI container inject it.
                var studentService = new StudentServiceWithoutDI();

                return Results.Ok(new
                {
                    Approach = "Minimal API Without DI (Manual 'new StudentServiceWithoutDI()' -> 'new EmailService()')",
                    Name = studentService.GetStudentName(),
                    Age = studentService.GetStudentAge()
                });
            })
            .WithName("GetStudentWithoutDI");

            // MINIMAL API WITHOUT DI (Registration + Email without DI):
            // Manually creates StudentServiceWithoutDI, which manually creates EmailService.
            group.MapPost("/register-without-di", () =>
            {
                var studentService = new StudentServiceWithoutDI();
                string result = studentService.RegisterStudent();

                return Results.Ok(new
                {
                    Approach = "Minimal API Without DI (Manual 'new' everywhere)",
                    Message = result
                });
            })
            .WithName("RegisterStudentWithoutDI");
        }
    }
}
