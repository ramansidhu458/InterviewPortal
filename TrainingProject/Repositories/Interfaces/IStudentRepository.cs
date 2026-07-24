using TrainingProject.Models;

namespace TrainingProject.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        List<Student>GetAllStudent();

        void CreateStudent(Student student);

        void UpdateStudent(Student student);

        void DeleteStudent(int id );
    }
}
