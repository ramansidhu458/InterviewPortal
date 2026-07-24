using TrainingProject.Models;

namespace TrainingProject.Services.Interfaces
{
    public interface IStudentService
    {
        List<Student>GetAllStudent();

        void CreateStudent(Student student);

        void UpdateStudent(Student student);

        void DeleteStudent(int id );
    }
}
