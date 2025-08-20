using QuizApp.Models;

namespace QuizApp.Services
{
    public class QuizService : IQuizService
    {
        public double CalculateAverageDifficulty(List<Question> questions)
        {
            if (questions.Count == 0) return 0;
            var sum = questions.Sum(q => q.Difficulty);
            return Math.Round((double)sum / questions.Count, 1);
        }

        public int CalculateScore(List<Question> questions, List<int> answers)
        {
            int correct = 0;
            for (int i = 0; i < questions.Count && i < answers.Count; i++)
            {
                if (answers[i] == questions[i].CorrectAnswer)
                {
                    correct++;
                }
            }
            return correct;
        }

        public QuizAnalytics CalculateDetailedScore(List<Question> questions, List<int> answers, int timeSpent)
        {
            var score = CalculateScore(questions, answers);
            var percentage = (int)Math.Round((double)score / questions.Count * 100);
            var averageDifficulty = CalculateAverageDifficulty(questions);
            var timePerQuestion = (int)Math.Round((double)timeSpent / questions.Count);

            var categoryStats = new Dictionary<string, (int correct, int total)>();
            var difficultyStats = new Dictionary<int, (int correct, int total)>();

            var detailedAnswers = new List<DetailedAnswer>();
            for (int i = 0; i < questions.Count && i < answers.Count; i++)
            {
                var question = questions[i];
                var isCorrect = answers[i] == question.CorrectAnswer;

                // Update category stats
                if (!categoryStats.ContainsKey(question.Category))
                    categoryStats[question.Category] = (0, 0);
                
                var catStat = categoryStats[question.Category];
                catStat.total++;
                if (isCorrect) catStat.correct++;
                categoryStats[question.Category] = catStat;

                // Update difficulty stats
                if (!difficultyStats.ContainsKey(question.Difficulty))
                    difficultyStats[question.Difficulty] = (0, 0);
                
                var diffStat = difficultyStats[question.Difficulty];
                diffStat.total++;
                if (isCorrect) diffStat.correct++;
                difficultyStats[question.Difficulty] = diffStat;

                detailedAnswers.Add(new DetailedAnswer
                {
                    QuestionId = question.Id,
                    SelectedAnswer = answers[i],
                    CorrectAnswer = question.CorrectAnswer,
                    IsCorrect = isCorrect,
                    Difficulty = question.Difficulty,
                    Category = question.Category
                });
            }

            var categoryBreakdown = categoryStats.Select(kvp => new CategoryBreakdown
            {
                Category = kvp.Key,
                Correct = kvp.Value.correct,
                Total = kvp.Value.total,
                Percentage = (int)Math.Round((double)kvp.Value.correct / kvp.Value.total * 100)
            }).ToList();

            var difficultyBreakdown = difficultyStats.Select(kvp => new DifficultyBreakdown
            {
                Difficulty = kvp.Key,
                Correct = kvp.Value.correct,
                Total = kvp.Value.total,
                Percentage = (int)Math.Round((double)kvp.Value.correct / kvp.Value.total * 100)
            }).OrderBy(d => d.Difficulty).ToList();

            string performanceLevel = percentage switch
            {
                >= 90 => "Excellent",
                >= 75 => "Good",
                >= 60 => "Average",
                _ => "Needs Improvement"
            };

            var recommendations = new List<string>();

            if (percentage < 60)
                recommendations.Add("Consider reviewing the fundamentals before attempting more quizzes.");

            if (timePerQuestion > 60)
                recommendations.Add("Try to improve your response time by practicing more questions.");

            // Find weakest category
            if (categoryBreakdown.Any())
            {
                var weakestCategory = categoryBreakdown.OrderBy(c => c.Percentage).First();
                if (weakestCategory.Percentage < 70)
                    recommendations.Add($"Focus on improving your knowledge in {weakestCategory.Category}.");
            }

            // Find difficulty struggles
            var strugglingDifficulties = difficultyBreakdown.Where(d => d.Percentage < 50).ToList();
            if (strugglingDifficulties.Any())
            {
                var diffLevels = string.Join(", ", strugglingDifficulties.Select(d => d.Difficulty));
                recommendations.Add($"Practice more questions at difficulty levels: {diffLevels}.");
            }

            if (!recommendations.Any())
                recommendations.Add("Great job! Keep practicing to maintain your excellent performance.");

            return new QuizAnalytics
            {
                Score = score,
                TotalQuestions = questions.Count,
                Percentage = percentage,
                AverageDifficulty = averageDifficulty,
                TimeSpent = timeSpent,
                TimePerQuestion = timePerQuestion,
                CategoryBreakdown = categoryBreakdown,
                DifficultyBreakdown = difficultyBreakdown,
                Answers = detailedAnswers,
                PerformanceLevel = performanceLevel,
                Recommendations = recommendations
            };
        }

        public string GetPerformanceColor(int percentage)
        {
            return percentage switch
            {
                >= 90 => "text-success",
                >= 75 => "text-primary",
                >= 60 => "text-warning",
                _ => "text-danger"
            };
        }

        public string GetPerformanceBadgeColor(string level)
        {
            return level switch
            {
                "Excellent" => "badge bg-success",
                "Good" => "badge bg-primary",
                "Average" => "badge bg-warning",
                "Needs Improvement" => "badge bg-danger",
                _ => "badge bg-secondary"
            };
        }
    }
}
