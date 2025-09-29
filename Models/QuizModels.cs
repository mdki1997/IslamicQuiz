namespace IslamicQuiz.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectAnswerIndex { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public class QuizResult
    {
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double Percentage => TotalQuestions > 0 ? (double)CorrectAnswers / TotalQuestions * 100 : 0;
        public List<QuestionResult> Results { get; set; } = new List<QuestionResult>();
    }

    public class QuestionResult
    {
        public Question Question { get; set; } = new Question();
        public int UserAnswer { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class QuizSubmission
    {
        public Dictionary<int, int> Answers { get; set; } = new Dictionary<int, int>();
    }

    public class QuizHistory
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double Percentage { get; set; }
    }

    public class ScoreStatistics
    {
        public int TotalQuizzesTaken { get; set; }
        public double AverageScore { get; set; }
        public double BestScore { get; set; }
        public double LatestScore { get; set; }
        public List<QuizHistory> RecentQuizzes { get; set; } = new List<QuizHistory>();
        public int TotalQuestionsAnswered { get; set; }
        public int TotalCorrectAnswers { get; set; }
    }
}