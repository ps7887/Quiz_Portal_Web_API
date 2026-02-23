using System;
using System.Collections.Generic;

namespace Quiz_Portal_Web_API.Models;

public partial class Quiz
{
    public int QuizId { get; set; }

    public string? Title { get; set; }

    public int? CreatedBy { get; set; }

    public string? Questions { get; set; }

    public int? TotalMarks { get; set; }

    public virtual Userinfo? CreatedByNavigation { get; set; }

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
}
