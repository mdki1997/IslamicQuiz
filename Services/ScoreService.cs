using IslamicQuiz.Models;

namespace IslamicQuiz.Services
{
    public class ScoreService : IScoreService
    {
        private static readonly List<QuizHistory> _quizHistory = new List<QuizHistory>();
        private static int _nextId = 1;
        private readonly IQuestionService _questionService;

        public ScoreService(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        public void SaveScore(string userName, QuizResult result)
        {
            var history = new QuizHistory
            {
                Id = _nextId++,
                UserName = userName,
                CompletedAt = DateTime.Now,
                TotalQuestions = result.TotalQuestions,
                CorrectAnswers = result.CorrectAnswers,
                Percentage = result.Percentage
            };

            _quizHistory.Add(history);
        }

        public ScoreStatistics GetUserStatistics(string userName)
        {
            var userQuizzes = _quizHistory
                .Where(q => q.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(q => q.CompletedAt)
                .ToList();

            if (!userQuizzes.Any())
            {
                return new ScoreStatistics();
            }

            var stats = new ScoreStatistics
            {
                TotalQuizzesTaken = userQuizzes.Count,
                AverageScore = userQuizzes.Average(q => q.Percentage),
                BestScore = userQuizzes.Max(q => q.Percentage),
                LatestScore = userQuizzes.First().Percentage,
                RecentQuizzes = userQuizzes.Take(10).ToList(),
                TotalQuestionsAnswered = userQuizzes.Sum(q => q.TotalQuestions),
                TotalCorrectAnswers = userQuizzes.Sum(q => q.CorrectAnswers)
            };

            return stats;
        }

        public List<QuizHistory> GetLeaderboard(int count)
        {
            return _quizHistory
                .GroupBy(q => q.UserName.ToLower())
                .Select(g => new
                {
                    UserName = g.First().UserName,
                    BestScore = g.Max(q => q.Percentage),
                    BestQuiz = g.OrderByDescending(q => q.Percentage).First()
                })
                .OrderByDescending(x => x.BestScore)
                .Take(count)
                .Select(x => x.BestQuiz)
                .ToList();
        }
    }
}