using Microsoft.AspNetCore.Mvc;
using IslamicQuiz.Models;
using IslamicQuiz.Services;

namespace IslamicQuiz.Controllers
{
    public class HomeController : Controller
    {
        private readonly IQuestionService _questionService;
        private readonly IScoreService _scoreService;

        public HomeController(IQuestionService questionService, IScoreService scoreService)
        {
            _questionService = questionService;
            _scoreService = scoreService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Quiz()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("SetName");
            }
            
            var questions = _questionService.GetRandomQuestions(10);
            return View(questions);
        }

        [HttpPost]
        public IActionResult SubmitQuiz([FromBody] QuizSubmission submission)
        {
            var userName = HttpContext.Session.GetString("UserName");
            var result = _questionService.EvaluateQuiz(submission.Answers);
            
            if (!string.IsNullOrEmpty(userName))
            {
                _scoreService.SaveScore(userName, result);
            }
            
            return Json(result);
        }

        public IActionResult Scores()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("SetName");
            }
            
            var stats = _scoreService.GetUserStatistics(userName);
            return View(stats);
        }

        public IActionResult Leaderboard()
        {
            var topScores = _scoreService.GetLeaderboard(10);
            return View(topScores);
        }

        public IActionResult SetName()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SetName(string userName)
        {
            if (!string.IsNullOrWhiteSpace(userName))
            {
                HttpContext.Session.SetString("UserName", userName.Trim());
                return RedirectToAction("Quiz");
            }
            
            ViewBag.Error = "Please enter a valid name";
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}