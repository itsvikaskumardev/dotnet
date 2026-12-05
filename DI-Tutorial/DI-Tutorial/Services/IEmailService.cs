namespace DI_Tutorial.Services
{
    // Interface defines the email contract without implementation.
    // Using IEmailService allows us to swap implementations (e.g., RealEmailService vs MockEmailService)
    // in Program.cs without changing StudentService.
    public interface IEmailService
    {
        string SendEmail();
    }
}
