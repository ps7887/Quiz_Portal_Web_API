using System;
using System.Collections.Generic;

namespace Quiz_Portal_Web_API.Models;

public partial class QuizAttempt
{
    public int AttemptId { get; set; }

    public int? UserId { get; set; }

    public int? QuizId { get; set; }

    public string? Answers { get; set; }

    public int? Score { get; set; }

    public DateTime? AttemptedAt { get; set; }

    public virtual Quiz? Quiz { get; set; }

    public virtual Userinfo? User { get; set; }
}
