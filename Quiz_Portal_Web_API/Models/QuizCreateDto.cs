namespace Quiz_Portal_Web_API.Models
{
    public class QuizCreateDto
    {
        public string Title { get; set; }

        public int CreatedBy { get; set; }

        public List<QuestionDto> Questions { get; set; }

        public int TotalMarks { get; set; }
    }
}