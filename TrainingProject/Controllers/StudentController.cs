using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TrainingProject.Data;
using TrainingProject.Models;
using TrainingProject.Repositories.Interfaces;
using TrainingProject.Services;
using TrainingProject.Services.Interfaces;

namespace WebApplicationWithDB.Controllers
{
    [ApiController]
    [Route("api")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        [HttpGet("GetAllStudent")]
        public ActionResult GetAllStudent()
        {
            var result = _studentRepository.GetAllStudent();
            return Ok(result);
        }
         [HttpPost("CreateStudent")]
        public ActionResult CreateStudent(Student student)
        {
            _studentRepository.CreateStudent(student);
            return Ok("Student Added Successfully");
        }
        [HttpPut("UpdateStudent")]
        public ActionResult UpdateStudent(Student student) 
        {
            _studentRepository.UpdateStudent(student);
            return Ok("Student Updated Successfully");
        }
        [HttpDelete("DeleteStudent")]
        public ActionResult DeleteStudent(int id)  //1
        {
            _studentRepository.DeleteStudent(id);
                return Ok("Student Deleted Successfully");

        }
    }
}


    
