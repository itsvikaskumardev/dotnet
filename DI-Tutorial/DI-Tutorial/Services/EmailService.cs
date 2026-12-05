namespace DI_Tutorial.Services
{
    // Concrete implementation of IEmailService.
    // Registered in Program.cs with AddScoped<IEmailService, EmailService>()
    // so the DI Container creates and injects it wherever IEmailService is requested.
    public class EmailService : IEmailService
    {
        public string SendEmail()
        {
            Console.WriteLine("Email sent successfully!");
            return "Email sent successfully!";
        }
    }
}
