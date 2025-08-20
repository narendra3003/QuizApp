using QuizApp.Models;

namespace QuizApp.Services
{
    public interface IQuizService
    {
        double CalculateAverageDifficulty(List<Question> questions);
        int CalculateScore(List<Question> questions, List<int> answers);
        QuizAnalytics CalculateDetailedScore(List<Question> questions, List<int> answers, int timeSpent);
        string GetPerformanceColor(int percentage);
        string GetPerformanceBadgeColor(string level);
    }
}
