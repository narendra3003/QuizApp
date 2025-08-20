using Microsoft.AspNetCore.Mvc;
using QuizApp.Models;
using QuizApp.Services;

namespace QuizApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IQuestionService _questionService;

        public HomeController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        public async Task<IActionResult> Index()
        {
            var allQuestions = await _questionService.GetAllQuestionsAsync();
            var categories = allQuestions.Select(q => q.Category).Distinct().ToList();
            
            ViewBag.Categories = categories;
            ViewBag.TotalQuestions = allQuestions.Count;
            
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
