using Microsoft.AspNetCore.Mvc;
using QuizApp.Services;

namespace QuizApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizApiController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly IQuizService _quizService;

        public QuizApiController(IQuestionService questionService, IQuizService quizService)
        {
            _questionService = questionService;
            _quizService = quizService;
        }

        [HttpGet("questions")]
        public async Task<IActionResult> GetQuestions(int difficulty = 5, int count = 10)
        {
            var questions = await _questionService.GetQuestionsByDifficultyAsync(difficulty, count);
            return Ok(questions);
        }

        [HttpGet("questions/category/{category}")]
        public async Task<IActionResult> GetQuestionsByCategory(string category)
        {
            var questions = await _questionService.GetQuestionsByCategoryAsync(category);
            return Ok(questions);
        }

        [HttpGet("questions/all")]
        public async Task<IActionResult> GetAllQuestions()
        {
            var questions = await _questionService.GetAllQuestionsAsync();
            return Ok(questions);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetQuizStats()
        {
            var questions = await _questionService.GetAllQuestionsAsync();
            
            var stats = new
            {
                totalQuestions = questions.Count,
                categories = questions.GroupBy(q => q.Category).Select(g => new { category = g.Key, count = g.Count() }),
                averageDifficulty = _quizService.CalculateAverageDifficulty(questions),
                difficultyRange = new { min = questions.Min(q => q.Difficulty), max = questions.Max(q => q.Difficulty) }
            };
            
            return Ok(stats);
        }
    }
}
