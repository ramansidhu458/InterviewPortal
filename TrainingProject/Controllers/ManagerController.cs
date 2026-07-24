using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TrainingProject.Controllers
{
    [Authorize(Roles = "manager")]
    public class ManagerController : BaseController
    {
        [HttpGet("GEtManagerProfileData")]
        public ActionResult GetProfileData()
        {
            return Ok("Manager Profile ");
        }
    }
}
