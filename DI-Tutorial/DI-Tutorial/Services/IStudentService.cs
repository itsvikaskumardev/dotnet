namespace DI_Tutorial.Services
{
    // Interface defines only abstract members (contract without implementation).
    // We use interfaces to achieve abstraction and loose coupling in Dependency Injection.
    public interface IStudentService
    {
        string GetStudentName();
        int GetStudentAge();
        string RegisterStudent();
    }
}
