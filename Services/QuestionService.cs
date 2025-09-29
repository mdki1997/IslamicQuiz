using IslamicQuiz.Models;

namespace IslamicQuiz.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly List<Question> _questions;

        public QuestionService()
        {
            _questions = InitializeQuestions();
        }

        public List<Question> GetRandomQuestions(int count)
        {
            var random = new Random();
            return _questions.OrderBy(x => random.Next()).Take(count).ToList();
        }

        public QuizResult EvaluateQuiz(Dictionary<int, int> answers)
        {
            var result = new QuizResult();
            
            foreach (var answer in answers)
            {
                var question = _questions.FirstOrDefault(q => q.Id == answer.Key);
                if (question != null)
                {
                    var isCorrect = answer.Value == question.CorrectAnswerIndex;
                    result.Results.Add(new QuestionResult
                    {
                        Question = question,
                        UserAnswer = answer.Value,
                        IsCorrect = isCorrect
                    });

                    if (isCorrect)
                        result.CorrectAnswers++;
                }
            }

            result.TotalQuestions = result.Results.Count;
            return result;
        }

        public List<Question> GetAllQuestions()
        {
            return _questions;
        }

        private List<Question> InitializeQuestions()
        {
            return new List<Question>
            {
                new Question { Id = 1, Text = "How many chapters (Surahs) are there in the Quran?", Options = new List<string> { "110", "114", "115", "120" }, CorrectAnswerIndex = 1, Category = "Quran" },
                new Question { Id = 2, Text = "What is the first pillar of Islam?", Options = new List<string> { "Salah (Prayer)", "Shahada (Declaration of Faith)", "Zakat (Charity)", "Hajj (Pilgrimage)" }, CorrectAnswerIndex = 1, Category = "Five Pillars" },
                new Question { Id = 3, Text = "In which city was Prophet Muhammad (PBUH) born?", Options = new List<string> { "Medina", "Mecca", "Jerusalem", "Damascus" }, CorrectAnswerIndex = 1, Category = "Islamic History" },
                new Question { Id = 4, Text = "What is the name of the holy month of fasting?", Options = new List<string> { "Rajab", "Shaban", "Ramadan", "Dhul Hijjah" }, CorrectAnswerIndex = 2, Category = "Islamic Calendar" },
                new Question { Id = 5, Text = "How many times do Muslims pray daily?", Options = new List<string> { "3", "4", "5", "6" }, CorrectAnswerIndex = 2, Category = "Prayer" },
                new Question { Id = 6, Text = "What is the Qibla?", Options = new List<string> { "The call to prayer", "The direction Muslims face during prayer", "The holy book", "The pilgrimage to Mecca" }, CorrectAnswerIndex = 1, Category = "Prayer" },
                new Question { Id = 7, Text = "Which angel brought revelations to Prophet Muhammad (PBUH)?", Options = new List<string> { "Angel Michael", "Angel Gabriel (Jibril)", "Angel Raphael", "Angel Israfil" }, CorrectAnswerIndex = 1, Category = "Islamic Beliefs" },
                new Question { Id = 8, Text = "What is the first Surah in the Quran?", Options = new List<string> { "Al-Baqarah", "Al-Fatiha", "Al-Ikhlas", "An-Nas" }, CorrectAnswerIndex = 1, Category = "Quran" },
                new Question { Id = 9, Text = "What percentage of wealth should Muslims give as Zakat?", Options = new List<string> { "2.5%", "5%", "10%", "20%" }, CorrectAnswerIndex = 0, Category = "Five Pillars" },
                new Question { Id = 10, Text = "In which year did the Hijra (migration to Medina) occur?", Options = new List<string> { "610 CE", "615 CE", "622 CE", "630 CE" }, CorrectAnswerIndex = 2, Category = "Islamic History" },
                new Question { Id = 11, Text = "What is the Kaaba?", Options = new List<string> { "A type of prayer", "The cube-shaped building in Mecca", "A religious festival", "An Islamic month" }, CorrectAnswerIndex = 1, Category = "Hajj" },
                new Question { Id = 12, Text = "Which prophet is known as Khalilullah (Friend of Allah)?", Options = new List<string> { "Prophet Moses", "Prophet Jesus", "Prophet Abraham", "Prophet Muhammad" }, CorrectAnswerIndex = 2, Category = "Prophets" },
                new Question { Id = 13, Text = "What does 'Islam' mean?", Options = new List<string> { "Peace", "Submission to Allah", "Both peace and submission", "Prayer" }, CorrectAnswerIndex = 2, Category = "Islamic Beliefs" },
                new Question { Id = 14, Text = "How many Prophets are mentioned by name in the Quran?", Options = new List<string> { "25", "30", "20", "15" }, CorrectAnswerIndex = 0, Category = "Prophets" },
                new Question { Id = 15, Text = "What is the night journey of Prophet Muhammad called?", Options = new List<string> { "Hijra", "Isra and Miraj", "Laylat al-Qadr", "Mubahala" }, CorrectAnswerIndex = 1, Category = "Islamic History" }
            };
        }
    }
}