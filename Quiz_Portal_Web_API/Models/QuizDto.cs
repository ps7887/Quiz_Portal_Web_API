namespace Quiz_Portal_Web_API.Models
{
    public class QuizDto
    {
        public int QuizId { get; set; }
        public string Title { get; set; } 
        public List<QuestionDto>Questions { get; set; }
        public int TotalMarks { get; set; }
    }
}
