using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TrainingProject.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : BaseController
    {
        [HttpGet("GEtAdminProfileData")]
       public ActionResult GetProfileData()
        {
            return Ok("Admin Profile ");
        }
    }
}
