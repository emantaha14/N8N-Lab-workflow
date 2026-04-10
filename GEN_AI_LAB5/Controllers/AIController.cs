using GEN_AI_LAB5.Models;
using GEN_AI_LAB5.Services;
using Microsoft.AspNetCore.Mvc;

namespace GEN_AI_LAB5.Controllers
{
    public class AIController : Controller
    {
        private readonly IAIService _aiService;

        public AIController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new QuestionRequest());
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Ask([FromForm] string question)
        {
            var model = new QuestionRequest { 
                Question = question ?? string.Empty,
                UserPrompt = question ?? string.Empty 
            };

            if (string.IsNullOrWhiteSpace(model.Question))
            {
                ViewBag.ErrorMessage = "Please enter a question before submitting.";
                return View("Index", model);
            }

            try
            {
                var response = await _aiService.AskAsync(model);
                ViewBag.Answer = response.Answer;
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "We could not reach the AI service right now. Please try again in a moment.";
            }

            return View("Index", model);
        }
    }
}