using Microsoft.EntityFrameworkCore;
using TrainingProject.Data;
using TrainingProject.Models;
using TrainingProject.Services.Interfaces;
using TrainingProject.Repositories.Interfaces;
namespace TrainingProject.Services
{
    public class StudentService : IStudentService
    {

        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository ;
        }
        public void CreateStudent(Student student)
        {
            _studentRepository.CreateStudent(student);
        }

        public void DeleteStudent(int id)
        {
            _studentRepository.DeleteStudent(id);
        }

        public List<Student> GetAllStudent()
        {
           return  _studentRepository.GetAllStudent();
        }

        public void UpdateStudent(Student student)
        {
            _studentRepository.UpdateStudent(student);



        }
    }
}
