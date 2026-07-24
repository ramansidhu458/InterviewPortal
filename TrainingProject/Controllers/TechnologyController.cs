using Microsoft.AspNetCore.Mvc;
using TrainingProject.Data;
using TrainingProject.Models;


namespace TrainingProject.Controllers
{
    [ApiController]
    [Route("api")]
    public class TechnologyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TechnologyController(AppDbContext context)
        {
            _context = context;
        }



        [HttpGet("GetAllTechnologies")]
        public ActionResult GetAllTechnologies()
        {
            var result = _context.Technologies.ToList();
            return Ok(result);
        }




        [HttpPost("CreateTechnology")]
        public ActionResult CreateTechnology(Technology technology)
        {
            _context.Technologies.Add(technology);
            _context.SaveChanges();
            return Ok("Technology Added Successfully");
        }





        [HttpPut("UpdateTechnology")]
        public ActionResult UpdateTechnology(Technology technology)
        {
            var currentTechnology = _context.Technologies.Where(x => x.Id == technology.Id).FirstOrDefault();

            if (currentTechnology != null)
            {
                currentTechnology.Name = technology.Name;
                _context.SaveChanges();

                return Ok("Technology Updated Successfully");
            }

            return Ok("No record found");


        }



        [HttpDelete("DeleteTechnology")]
        public ActionResult DeleteTechnology(int id)  //1
        {
            var currentTechnology = _context.Technologies.Where(x => x.Id == id).FirstOrDefault();
            if (currentTechnology != null)
            {
                _context.Technologies.Remove(currentTechnology);
                _context.SaveChanges();
                return Ok("Technology Deleted Successfully");
            }
            return Ok("No record found");
        }


    }
}