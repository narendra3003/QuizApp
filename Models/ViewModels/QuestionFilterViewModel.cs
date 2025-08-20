namespace QuizApp.Models.ViewModels
{
    public class QuestionFilterViewModel
    {
        public string? Search { get; set; }
        public string? Category { get; set; }
        public int? Difficulty { get; set; }
        public List<string> Categories { get; set; } = new List<string>();
        public List<int> Difficulties { get; set; } = new List<int>();
        public int TotalQuestions { get; set; }
        public int FilteredCount { get; set; }
    }
}
