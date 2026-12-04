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
        }
    }
}
