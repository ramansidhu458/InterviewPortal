using Microsoft.AspNetCore.Mvc;
using TrainingProject.Data;

namespace TrainingProject.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetProfile")]
        public ActionResult GetProfile()
        {
            var result = _context.Registrations.Where(x => x.Id == UserId).FirstOrDefault();
            return Ok(result);
    }
    }
}
