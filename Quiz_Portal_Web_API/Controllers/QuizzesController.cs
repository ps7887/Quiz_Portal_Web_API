using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz_Portal_Web_API.Models;
using System.Text.Json;

namespace Quiz_Portal_Web_API.Controllers
{
    [Route("api/quiz")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        public readonly QuizContext quizContext;

        public QuizzesController(QuizContext context)
        {
            quizContext = context;
        }

        //Get All Quizzes
        [HttpGet]
        public async Task<IActionResult> GetAllQuizzes()
        {
            var quizzes = await quizContext.Quizzes.ToListAsync();
            var result = quizzes.Select(q => new QuizDto
            {
                QuizId = q.QuizId,
                Title = q.Title,
                TotalMarks = q.TotalMarks ?? 0,
                Questions = string.IsNullOrEmpty(q.Questions) ? new List<QuestionDto>()
                        : JsonSerializer.Deserialize<List<QuestionDto>>(q.Questions)
            });
            return Ok(result);
        }
        //create Quiz
        [HttpPost]
        public async Task<IActionResult> CreateQuiz([FromBody] QuizCreateDto dto)
        {
            var quiz = new Quiz
            {
                Title = dto.Title,
                CreatedBy = dto.CreatedBy,
                Questions = JsonSerializer.Serialize(dto.Questions),
                TotalMarks = dto.TotalMarks
            };
            quizContext.Quizzes.Add(quiz);

            await quizContext.SaveChangesAsync();
            return Ok(quiz);
        }

        // Get Quiz By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuizById(int id)
        {
            var quiz = await quizContext.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound();

            return Ok(quiz);
        }

        //Delete Quiz
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz(int id)
        {
            var quiz = await quizContext.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound();

            quizContext.Quizzes.Remove(quiz);
            await quizContext.SaveChangesAsync();

            return Ok("Quiz deleted successfully");
        }

        //Update Quiz
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuiz(int id, [FromBody] QuizCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var quiz = await quizContext.Quizzes
                .FirstOrDefaultAsync(q => q.QuizId == id);

            if (quiz == null)
                return NotFound($"Quiz with id {id} not found");

            quiz.Title = dto.Title;
            quiz.TotalMarks = dto.TotalMarks;
            quiz.Questions = JsonSerializer.Serialize(dto.Questions);

            await quizContext.SaveChangesAsync();

            return Ok(new { message = "Quiz updated successfully", quiz });
        }

    }
}
