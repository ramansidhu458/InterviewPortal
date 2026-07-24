using Microsoft.AspNetCore.Mvc;
using TrainingProject.Data;
using TrainingProject.Models;

namespace TrainingProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewQuestionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InterviewQuestionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetQuestionsByTechnology/{technologyId}")]
        public IActionResult GetQuestionsByTechnology(int technologyId)
        {
            var questions = _context.InterviewQuestions
                .Where(x => x.TechnologyId == technologyId)
                .ToList();

            if (questions.Count == 0)
            {
                return NotFound("No questions found");
            }

            return Ok(questions);
        }
    }
}