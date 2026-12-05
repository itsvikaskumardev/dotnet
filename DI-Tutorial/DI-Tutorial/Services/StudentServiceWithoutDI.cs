namespace DI_Tutorial.Services
{
    // =========================================================================
    // 1. WITHOUT DI (Tightly Coupled Example)
    // =========================================================================
    // Here StudentServiceWithoutDI manually creates its own EmailService using 'new'.
    // Problems without DI:
    // - Tight coupling: This class is locked to the concrete EmailService class.
    // - Hard to unit test: You cannot pass a fake/mock EmailService during testing.
    // - No lifetime management: The DI Container does not manage or dispose _emailService.
    public class StudentServiceWithoutDI
    {
        private readonly EmailService _emailService;

        public StudentServiceWithoutDI()
        {
            // Manually creating the dependency object instead of receiving it via constructor.
            _emailService = new EmailService();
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
            Console.WriteLine("Student registered! (Without DI)");

            // Calling manually created EmailService.
            string emailStatus = _emailService.SendEmail();
            return $"Student registered! (Without DI) -> {emailStatus}";
        }
    }
}
