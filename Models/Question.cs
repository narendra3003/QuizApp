namespace QuizApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectAnswer { get; set; } // Index of correct option (0-3)
        public int Difficulty { get; set; } // 1-10 scale
        public string Category { get; set; } = string.Empty;
    }
}
