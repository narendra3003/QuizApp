using Microsoft.AspNetCore.Mvc;
using QuizApp.Models;
using QuizApp.Services;
using System.Text.Json;

namespace QuizApp.Controllers
{
    public class QuizController : Controller
    {
        private readonly IQuestionService _questionService;
        private readonly IQuizService _quizService;

        public QuizController(IQuestionService questionService, IQuizService quizService)
        {
            _questionService = questionService;
            _quizService = quizService;
        }

        public async Task<IActionResult> Index(int difficulty = 5, int count = 10)
        {
            var questions = await _questionService.GetQuestionsByDifficultyAsync(difficulty, count);
            
            if (!questions.Any())
            {
                TempData["Error"] = "No questions found for the selected difficulty level.";
                return RedirectToAction("Index", "Home");
            }

            var averageDifficulty = _quizService.CalculateAverageDifficulty(questions);
            
            ViewBag.Questions = JsonSerializer.Serialize(questions);
            ViewBag.AverageDifficulty = averageDifficulty;
            ViewBag.TotalQuestions = questions.Count;
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Submit([FromBody] QuizSubmissionModel submission)
        {
            if (submission.QuestionIds == null || submission.Answers == null || 
                submission.QuestionIds.Count != submission.Answers.Count)
            {
                return BadRequest("Invalid submission data");
            }

            var questions = new List<Question>();
            foreach (var questionId in submission.QuestionIds)
            {
                var question = await _questionService.GetQuestionByIdAsync(questionId);
                if (question != null)
                {
                    questions.Add(question);
                }
            }

            if (questions.Count != submission.QuestionIds.Count)
            {
                return BadRequest("Some questions could not be found");
            }

            var analytics = _quizService.CalculateDetailedScore(questions, submission.Answers, submission.TimeSpent);
            
            // Store results in TempData for the results page
            TempData["QuizResults"] = JsonSerializer.Serialize(analytics);
            TempData["Questions"] = JsonSerializer.Serialize(questions);
            
            return Ok(new { success = true, redirectUrl = Url.Action("Index", "Results") });
        }
    }

    public class QuizSubmissionModel
    {
        public List<int> QuestionIds { get; set; } = new List<int>();
        public List<int> Answers { get; set; } = new List<int>();
        public int TimeSpent { get; set; }
    }
}
