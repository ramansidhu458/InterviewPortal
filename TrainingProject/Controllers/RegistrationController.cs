using Microsoft.AspNetCore.Mvc;
using TrainingProject.Data;
using TrainingProject.Models;

namespace TrainingProject.Controllers
{
    [ApiController]
    [Route("api")]
    public class RegistrationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }




        [HttpPost("Signup")]
        public ActionResult Signup(Registration registration)
        {
            Registration newReg = new Registration();


            newReg.FirstName = registration.FirstName;
            newReg.LastName = registration.LastName;
            newReg.EmailId = registration.EmailId;
            newReg.Password = BCrypt.Net.BCrypt.HashPassword(registration.Password);

            _context.Registrations.Add(newReg);

            _context.SaveChanges();

            return Ok("Registration Done Successfully");
        }



    }
}