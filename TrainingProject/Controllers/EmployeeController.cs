using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TrainingProject.Controllers
{
    [Authorize(Roles = "employee")]
    public class EmployeeController : BaseController
    {
        [HttpGet("GEtEmployeeProfileData")]
        public ActionResult GetProfileData()
        {
            return Ok("Employee Profile ");
        }
    }
}
