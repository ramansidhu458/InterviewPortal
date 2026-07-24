using Microsoft.EntityFrameworkCore;
using TrainingProject.Data;
using TrainingProject.Models;
using TrainingProject.Repositories.Interfaces;
using TrainingProject.Services.Interfaces;

namespace TrainingProject.Services
{
    public class StudentRepository : IStudentRepository
    {

        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }
        public void CreateStudent(Student student)
        {
            Student newStudent = new Student();
            newStudent.Name = student.Name;
            newStudent.Age = student.Age;

            _context.Studentsss.Add(newStudent);
            _context.SaveChanges();



        }

        public void DeleteStudent(int id)
        {
            var currentStudent = _context.Studentsss.Where(x => x.Id == id).FirstOrDefault();  // 1 aman, 33
            if (currentStudent != null)
            {
                _context.Studentsss.Remove(currentStudent);
                _context.SaveChanges();


            }

        }

        public List<Student> GetAllStudent()
        {
            var result = _context.Studentsss.ToList();
            return result;
        }

        public void UpdateStudent(Student student)
        {
            var currentStudent = _context.Studentsss.Where(x => x.Id == student.Id).FirstOrDefault();  //1, Aman, 33

            if (currentStudent != null)
            {
                currentStudent.Name = student.Name; //Gopal
                currentStudent.Age = student.Age;   // 10
                _context.SaveChanges();



            }
        }
    }
}
