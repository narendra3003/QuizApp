using QuizApp.Models;
using Microsoft.EntityFrameworkCore;

namespace QuizApp.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly QuizDbContext _context;

        public QuestionService(QuizDbContext context)
        {
            _context = context;
        }

        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            return await _context.Questions.ToListAsync();
        }

        public async Task<List<Question>> GetQuestionsByDifficultyAsync(int targetDifficulty, int count = 10)
        {
            const int difficultyRange = 2;
            var filteredQuestions = await _context.Questions
                .Where(q => Math.Abs(q.Difficulty - targetDifficulty) <= difficultyRange)
                .ToListAsync();

            var random = new Random();
            var shuffled = filteredQuestions.OrderBy(x => random.Next()).ToList();
            return shuffled.Take(Math.Min(count, shuffled.Count)).ToList();
        }

        public async Task<List<Question>> GetQuestionsByCategoryAsync(string category)
        {
            return await _context.Questions
                .Where(q => q.Category == category)
                .ToListAsync();
        }

        public async Task<Question?> GetQuestionByIdAsync(int id)
        {
            return await _context.Questions.FindAsync(id);
        }

        public async Task SeedQuestionsAsync()
        {
            if (await _context.Questions.AnyAsync())
                return; // Already seeded

            var questions = new List<Question>
            {
                // Easy Questions (Difficulty 1-3)
                new Question { Id = 1, QuestionText = "What is the capital of France?", Options = new List<string> { "London", "Berlin", "Paris", "Madrid" }, CorrectAnswer = 2, Difficulty = 1, Category = "Geography" },
                new Question { Id = 2, QuestionText = "What is 2 + 2?", Options = new List<string> { "3", "4", "5", "6" }, CorrectAnswer = 1, Difficulty = 1, Category = "Mathematics" },
                new Question { Id = 3, QuestionText = "Which planet is closest to the Sun?", Options = new List<string> { "Venus", "Mercury", "Earth", "Mars" }, CorrectAnswer = 1, Difficulty = 2, Category = "Science" },
                new Question { Id = 4, QuestionText = "What color do you get when you mix red and white?", Options = new List<string> { "Purple", "Orange", "Pink", "Yellow" }, CorrectAnswer = 2, Difficulty = 1, Category = "Art" },
                new Question { Id = 5, QuestionText = "How many days are there in a week?", Options = new List<string> { "5", "6", "7", "8" }, CorrectAnswer = 2, Difficulty = 1, Category = "General Knowledge" },

                // Medium Questions (Difficulty 4-6)
                new Question { Id = 6, QuestionText = "What is the largest mammal in the world?", Options = new List<string> { "African Elephant", "Blue Whale", "Giraffe", "Hippopotamus" }, CorrectAnswer = 1, Difficulty = 4, Category = "Biology" },
                new Question { Id = 7, QuestionText = "In which year did World War II end?", Options = new List<string> { "1944", "1945", "1946", "1947" }, CorrectAnswer = 1, Difficulty = 5, Category = "History" },
                new Question { Id = 8, QuestionText = "What is the chemical symbol for gold?", Options = new List<string> { "Go", "Gd", "Au", "Ag" }, CorrectAnswer = 2, Difficulty = 5, Category = "Chemistry" },
                new Question { Id = 9, QuestionText = "Which programming language is known for its use in web development?", Options = new List<string> { "Python", "JavaScript", "C++", "Java" }, CorrectAnswer = 1, Difficulty = 4, Category = "Technology" },
                new Question { Id = 10, QuestionText = "What is the square root of 64?", Options = new List<string> { "6", "7", "8", "9" }, CorrectAnswer = 2, Difficulty = 4, Category = "Mathematics" },

                // Hard Questions (Difficulty 7-10)
                new Question { Id = 11, QuestionText = "What is the powerhouse of the cell?", Options = new List<string> { "Nucleus", "Ribosome", "Mitochondria", "Endoplasmic Reticulum" }, CorrectAnswer = 2, Difficulty = 7, Category = "Biology" },
                new Question { Id = 12, QuestionText = "Who wrote the novel '1984'?", Options = new List<string> { "Aldous Huxley", "George Orwell", "Ray Bradbury", "Kurt Vonnegut" }, CorrectAnswer = 1, Difficulty = 6, Category = "Literature" },
                new Question { Id = 13, QuestionText = "What is the derivative of x²?", Options = new List<string> { "x", "2x", "x²", "2x²" }, CorrectAnswer = 1, Difficulty = 8, Category = "Mathematics" },
                new Question { Id = 14, QuestionText = "Which element has the atomic number 79?", Options = new List<string> { "Silver", "Platinum", "Gold", "Mercury" }, CorrectAnswer = 2, Difficulty = 8, Category = "Chemistry" },
                new Question { Id = 15, QuestionText = "In computer science, what does 'API' stand for?", Options = new List<string> { "Application Programming Interface", "Advanced Programming Integration", "Automated Program Instruction", "Application Process Integration" }, CorrectAnswer = 0, Difficulty = 6, Category = "Technology" },

                // Additional questions to reach 30
                new Question { Id = 16, QuestionText = "What is the largest ocean on Earth?", Options = new List<string> { "Atlantic", "Indian", "Arctic", "Pacific" }, CorrectAnswer = 3, Difficulty = 2, Category = "Geography" },
                new Question { Id = 17, QuestionText = "Who painted the Mona Lisa?", Options = new List<string> { "Vincent van Gogh", "Leonardo da Vinci", "Pablo Picasso", "Michelangelo" }, CorrectAnswer = 1, Difficulty = 3, Category = "Art" },
                new Question { Id = 18, QuestionText = "What is the speed of light in vacuum?", Options = new List<string> { "299,792,458 m/s", "300,000,000 m/s", "299,000,000 m/s", "301,000,000 m/s" }, CorrectAnswer = 0, Difficulty = 9, Category = "Physics" },
                new Question { Id = 19, QuestionText = "Which country has the most time zones?", Options = new List<string> { "Russia", "United States", "China", "Canada" }, CorrectAnswer = 0, Difficulty = 7, Category = "Geography" },
                new Question { Id = 20, QuestionText = "What is the smallest prime number?", Options = new List<string> { "0", "1", "2", "3" }, CorrectAnswer = 2, Difficulty = 5, Category = "Mathematics" },
                new Question { Id = 21, QuestionText = "In Greek mythology, who is the king of the gods?", Options = new List<string> { "Apollo", "Zeus", "Poseidon", "Hades" }, CorrectAnswer = 1, Difficulty = 4, Category = "Mythology" },
                new Question { Id = 22, QuestionText = "What does 'HTTP' stand for?", Options = new List<string> { "HyperText Transfer Protocol", "High Transfer Text Protocol", "HyperText Transport Protocol", "High Text Transfer Protocol" }, CorrectAnswer = 0, Difficulty = 6, Category = "Technology" },
                new Question { Id = 23, QuestionText = "Which gas makes up approximately 78% of Earth's atmosphere?", Options = new List<string> { "Oxygen", "Carbon Dioxide", "Nitrogen", "Argon" }, CorrectAnswer = 2, Difficulty = 5, Category = "Science" },
                new Question { Id = 24, QuestionText = "What is the currency of Japan?", Options = new List<string> { "Yuan", "Won", "Yen", "Ringgit" }, CorrectAnswer = 2, Difficulty = 3, Category = "Geography" },
                new Question { Id = 25, QuestionText = "Who developed the theory of relativity?", Options = new List<string> { "Isaac Newton", "Albert Einstein", "Galileo Galilei", "Stephen Hawking" }, CorrectAnswer = 1, Difficulty = 4, Category = "Physics" },
                new Question { Id = 26, QuestionText = "What is the hardest natural substance on Earth?", Options = new List<string> { "Gold", "Iron", "Diamond", "Quartz" }, CorrectAnswer = 2, Difficulty = 3, Category = "Science" },
                new Question { Id = 27, QuestionText = "In which programming paradigm is JavaScript primarily used?", Options = new List<string> { "Object-Oriented", "Functional", "Procedural", "Multi-paradigm" }, CorrectAnswer = 3, Difficulty = 8, Category = "Technology" },
                new Question { Id = 28, QuestionText = "What is the pH of pure water?", Options = new List<string> { "6", "7", "8", "9" }, CorrectAnswer = 1, Difficulty = 6, Category = "Chemistry" },
                new Question { Id = 29, QuestionText = "Which Shakespeare play features the character Hamlet?", Options = new List<string> { "Macbeth", "Romeo and Juliet", "Hamlet", "Othello" }, CorrectAnswer = 2, Difficulty = 2, Category = "Literature" },
                new Question { Id = 30, QuestionText = "What is the time complexity of binary search?", Options = new List<string> { "O(n)", "O(log n)", "O(n²)", "O(1)" }, CorrectAnswer = 1, Difficulty = 9, Category = "Computer Science" }
            };

            _context.Questions.AddRange(questions);
            await _context.SaveChangesAsync();
        }
    }
}
