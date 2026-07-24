using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TrainingProject.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController : ControllerBase
    {
        protected int UserId => Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
       
    }
}