namespace DI_Tutorial.Services
{
    // Concrete implementation of IStudentService provided by the DI container.
    public class StudentService : IStudentService
    {
        public string GetStudentName()
        {
            return "Vikas Kumar";
        }

        public int GetStudentAge()
        {
            return 23;
        }
    }
}
