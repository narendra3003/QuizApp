using Microsoft.AspNetCore.Mvc;
using QuizApp.Services;

namespace QuizApp.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        public async Task<IActionResult> Index(string? category = null, int? difficulty = null, string? search = null)
        {
            var allQuestions = await _questionService.GetAllQuestionsAsync();
            
            // Apply filters
            var filteredQuestions = allQuestions.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                filteredQuestions = filteredQuestions.Where(q => q.Category == category);
            }

            if (difficulty.HasValue)
            {
                filteredQuestions = filteredQuestions.Where(q => q.Difficulty == difficulty.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                filteredQuestions = filteredQuestions.Where(q => 
                    q.QuestionText.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    q.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var questions = filteredQuestions.ToList();
            
            // Get statistics
            var categories = allQuestions.Select(q => q.Category).Distinct().OrderBy(c => c).ToList();
            var difficulties = allQuestions.Select(q => q.Difficulty).Distinct().OrderBy(d => d).ToList();
            
            ViewBag.Categories = categories;
            ViewBag.Difficulties = difficulties;
            ViewBag.TotalQuestions = allQuestions.Count;
            ViewBag.FilteredCount = questions.Count;
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedDifficulty = difficulty;
            ViewBag.SearchTerm = search;
            
            return View(questions);
        }

        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            var questions = await _questionService.GetAllQuestionsAsync();
            
            var categoryStats = questions
                .GroupBy(q => q.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .OrderBy(x => x.Category)
                .ToList();
                
            var difficultyStats = questions
                .GroupBy(q => q.Difficulty)
                .Select(g => new { Difficulty = g.Key, Count = g.Count() })
                .OrderBy(x => x.Difficulty)
                .ToList();

            return Json(new 
            { 
                totalQuestions = questions.Count,
                categories = categoryStats,
                difficulties = difficultyStats,
                averageDifficulty = questions.Average(q => q.Difficulty)
            });
        }
    }
}
