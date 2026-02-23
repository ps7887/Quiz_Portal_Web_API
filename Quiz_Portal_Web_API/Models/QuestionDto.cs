namespace Quiz_Portal_Web_API.Models
{
    public class QuestionDto
    {
        public string Question { get; set; }
        public List <string> Options { get;set; }
        public int CorrectAnswer { get; set; }
        public int Marks{ get; set; }
    }
}
