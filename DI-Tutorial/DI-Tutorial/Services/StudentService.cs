namespace DI_Tutorial.Services
{
    // =========================================================================
    // 2. WITH DI (Loosely Coupled Example using Constructor Injection)
    // =========================================================================
    // Concrete implementation of IStudentService provided by the DI container.
    // StudentService does NOT create EmailService with 'new'.
    // Instead, it asks for IEmailService in its constructor, and the DI Container
    // automatically creates and injects EmailService.
    public class StudentService : IStudentService
    {
        private readonly IEmailService _emailService;

        // Constructor Injection:
        // - StudentService(IEmailService emailService) -> Asking the DI Container for the dependency.
        // - DI Container -> Sees AddScoped<IEmailService, EmailService>() in Program.cs and provides it.
        public StudentService(IEmailService emailService)
        /*
          — Yahan StudentService khud new EmailService() nahi bana raha; constructor mein IEmailService maang raha hai.

         DI Container automatically EmailService create karke StudentService ko pass kar deta hai.
         */
        {
            _emailService = emailService;
        }

        public string GetStudentName()
        {
            return "Vikas Kumar";
        }

        public int GetStudentAge()
        {
            return 23;
        }

        public string RegisterStudent()
        {
            Console.WriteLine("Student registered! (With DI)");

            // Using the injected EmailService without ever calling 'new EmailService()'.
            string emailStatus = _emailService.SendEmail();
            return $"Student registered successfully! (With DI) -> {emailStatus}";
        }
    }
}
