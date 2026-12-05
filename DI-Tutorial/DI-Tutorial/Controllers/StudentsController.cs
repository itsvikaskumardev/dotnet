using DI_Tutorial.Services;
using Microsoft.AspNetCore.Mvc;

namespace DI_Tutorial.Controllers
{
    // =========================================================================
    // CONTROLLER EXAMPLE: With DI vs Without DI
    // =========================================================================
    // Execution flow (With DI):
    // HTTP Request -> StudentsController -> DI Container provides IStudentService
    //              -> StudentService constructor receives IEmailService -> EmailService.SendEmail()
    [ApiController]
    [Route("api/controller/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        // WITH DI (Constructor Injection in Controller):
        // We do NOT write 'new StudentService()' here.
        // ASP.NET Core's DI Container automatically creates StudentService (and injects EmailService into it)
        // and passes it to this controller constructor on every HTTP request.
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/controller/students
        // Uses the DI-injected _studentService.
        [HttpGet]
        public IActionResult GetStudentWithDI()
        {
            return Ok(new
            {
                Approach = "Controller With DI (Constructor Injection)",
                Name = _studentService.GetStudentName(),
                Age = _studentService.GetStudentAge()
            });
        }

        // POST: api/controller/students/register
        // Demonstrates nested DI through a Controller:
        // StudentsController -> receives IStudentService -> receives IEmailService -> SendEmail().
        [HttpPost("register")]
        public IActionResult RegisterStudentWithDI()
        {
            string result = _studentService.RegisterStudent();

            return Ok(new
            {
                Approach = "Controller With DI (StudentService + EmailService via DI)",
                Message = result
            });
        }

        // GET: api/controller/students/without-di
        // WITHOUT DI inside a Controller:
        // Manually instantiates StudentServiceWithoutDI (which manually does 'new EmailService()').
        [HttpGet("without-di")]
        public IActionResult GetStudentWithoutDI()
        {
            var studentService = new StudentServiceWithoutDI();

            return Ok(new
            {
                Approach = "Controller Without DI (Manual 'new StudentServiceWithoutDI()' -> 'new EmailService()')",
                Name = studentService.GetStudentName(),
                Age = studentService.GetStudentAge()
            });
        }

        // POST: api/controller/students/register-without-di
        // WITHOUT DI inside a Controller:
        // Both StudentServiceWithoutDI and EmailService are manually created with 'new'.
        [HttpPost("register-without-di")]
        public IActionResult RegisterStudentWithoutDI()
        {
            var studentService = new StudentServiceWithoutDI();
            string result = studentService.RegisterStudent();

            return Ok(new
            {
                Approach = "Controller Without DI (Manual 'new' everywhere)",
                Message = result
            });
        }
    }
}
