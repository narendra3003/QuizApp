namespace QuizApp.Models
{
    public class QuizResult
    {
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public double AverageDifficulty { get; set; }
        public int TimeSpent { get; set; }
        public List<QuizAnswer> Answers { get; set; } = new List<QuizAnswer>();
    }

    public class QuizAnswer
    {
        public int QuestionId { get; set; }
        public int SelectedAnswer { get; set; }
        public bool IsCorrect { get; set; }
    }
}
