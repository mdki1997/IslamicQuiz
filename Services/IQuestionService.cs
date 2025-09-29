using IslamicQuiz.Models;

namespace IslamicQuiz.Services
{
    public interface IQuestionService
    {
        List<Question> GetRandomQuestions(int count);
        QuizResult EvaluateQuiz(Dictionary<int, int> answers);
        List<Question> GetAllQuestions();
    }

    public interface IScoreService
    {
        void SaveScore(string userName, QuizResult result);
        ScoreStatistics GetUserStatistics(string userName);
        List<QuizHistory> GetLeaderboard(int count);
    }
}