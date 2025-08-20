namespace QuizApp.Models
{
    public class QuizAnalytics
    {
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int Percentage { get; set; }
        public double AverageDifficulty { get; set; }
        public int TimeSpent { get; set; }
        public int TimePerQuestion { get; set; }
        public List<CategoryBreakdown> CategoryBreakdown { get; set; } = new List<CategoryBreakdown>();
        public List<DifficultyBreakdown> DifficultyBreakdown { get; set; } = new List<DifficultyBreakdown>();
        public List<DetailedAnswer> Answers { get; set; } = new List<DetailedAnswer>();
        public string PerformanceLevel { get; set; } = string.Empty;
        public List<string> Recommendations { get; set; } = new List<string>();
    }

    public class CategoryBreakdown
    {
        public string Category { get; set; } = string.Empty;
        public int Correct { get; set; }
        public int Total { get; set; }
        public int Percentage { get; set; }
    }

    public class DifficultyBreakdown
    {
        public int Difficulty { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public int Percentage { get; set; }
    }

    public class DetailedAnswer
    {
        public int QuestionId { get; set; }
        public int SelectedAnswer { get; set; }
        public int CorrectAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public int Difficulty { get; set; }
        public string Category { get; set; } = string.Empty;
        public int? TimeSpent { get; set; }
    }
}
