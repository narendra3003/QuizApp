using QuizApp.Models;

namespace QuizApp.Services
{
    public interface IQuestionService
    {
        Task<List<Question>> GetAllQuestionsAsync();
        Task<List<Question>> GetQuestionsByDifficultyAsync(int targetDifficulty, int count = 10);
        Task<List<Question>> GetQuestionsByCategoryAsync(string category);
        Task<Question?> GetQuestionByIdAsync(int id);
        Task SeedQuestionsAsync();
    }
}
