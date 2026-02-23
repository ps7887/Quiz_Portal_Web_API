using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quiz_Portal_Web_API.Models;
using System.Security.Claims;
using System.Text.Json;

namespace Quiz_Portal_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizAttemptController : ControllerBase
    {
        private readonly QuizContext _context;

        public QuizAttemptController(QuizContext context)
        {
            _context = context;
        }

        [HttpPost("{quizId}")]
        public async Task<IActionResult> AttemptQuiz(
            int quizId,
            [FromBody] List<UserAnswerDto> userAnswers)
        {
            // var userid = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var quiz = await _context.Quizzes.FindAsync(quizId);
            if (quiz == null)
                return NotFound("Quiz not found");

            var questions = JsonSerializer.Deserialize<List<QuestionDto>>(quiz.Questions);

            int score = 0;

            foreach (var answer in userAnswers)
            {
                if (answer.QuestionIndex < questions.Count &&
                    questions[answer.QuestionIndex].CorrectAnswer == answer.SelectedOption)
                {
                    score += questions[answer.QuestionIndex].Marks;
                }
            }

            var attempt = new QuizAttempt
            {
                QuizId = quizId,
                // UserId = userid,
                Answers = JsonSerializer.Serialize(userAnswers),
                Score = score,
                AttemptedAt = DateTime.Now
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                quiz.QuizId,
                quiz.Title,
                Questions = JsonSerializer.Deserialize<List<QuestionDto>>(quiz.Questions),
                message = "Quiz attempted successfully",
                score
            });
        }
    }
}
