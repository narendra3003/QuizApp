using Microsoft.AspNetCore.Mvc;
using QuizApp.Models;
using QuizApp.Services;
using System.Text.Json;

namespace QuizApp.Controllers
{
    public class ResultsController : Controller
    {
        private readonly IQuizService _quizService;

        public ResultsController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        public IActionResult Index()
        {
            // Get results from TempData
            var resultsJson = TempData["QuizResults"] as string;
            var questionsJson = TempData["Questions"] as string;
            
            if (string.IsNullOrEmpty(resultsJson) || string.IsNullOrEmpty(questionsJson))
            {
                TempData["Error"] = "No quiz results found. Please take a quiz first.";
                return RedirectToAction("Index", "Home");
            }

            var analytics = JsonSerializer.Deserialize<QuizAnalytics>(resultsJson);
            var questions = JsonSerializer.Deserialize<List<Question>>(questionsJson);
            
            if (analytics == null || questions == null)
            {
                TempData["Error"] = "Invalid quiz results data.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Questions = questions;
            
            return View(analytics);
        }

        public IActionResult Dashboard()
        {
            // This would typically show historical results from a database
            // For now, we'll show a placeholder dashboard
            return View();
        }
    }
}
