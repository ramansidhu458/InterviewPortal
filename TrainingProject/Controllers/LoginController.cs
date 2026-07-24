using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TrainingProject.Data;
using TrainingProject.Models;

namespace TrainingProject.Controllers
{
    // DTO to properly bind JSON payload from Swagger and Frontend
    public class LoginDto
    {
        public string EmailId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public LoginController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDto request)
        {
            // 1. Validate inputs
            if (request == null || string.IsNullOrWhiteSpace(request.EmailId) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and Password are required." });
            }

            // 2. Search for user by email
            var user = _context.Registrations.FirstOrDefault(x => x.EmailId == request.EmailId);
            if (user == null)
            {
                return BadRequest(new { message = "Entered EmailId does not exist." });
            }

            // 3. Verify BCrypt Password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!isPasswordValid)
            {
                return BadRequest(new { message = "Wrong Entered Password." });
            }

            // 4. Generate JWT Token
            var keyString = _config["JwtToken:Key"];
            if (string.IsNullOrEmpty(keyString))
            {
                return StatusCode(500, new { message = "JWT secret key is not configured in appsettings.json" });
            }

            var jwtKey = Encoding.UTF8.GetBytes(keyString);
            var signingCred = new SigningCredentials(new SymmetricSecurityKey(jwtKey), SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.EmailId),
                new Claim(ClaimTypes.Role, user.Role ?? "employee")
            };

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _config["JwtToken:Issuer"],
                audience: _config["JwtToken:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: signingCred
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            // 5. Return structured JSON response
            return Ok(new { token });
        }
    }
}