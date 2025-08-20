namespace QuizApp.Models.ViewModels
{
    public class QuizStartViewModel
    {
        public int Difficulty { get; set; } = 5;
        public int Count { get; set; } = 10;
        public List<string> Categories { get; set; } = new List<string>();
        public int TotalQuestions { get; set; }
    }
}
