using QuizApp.Models;
using QuizApp.Services;
using Microsoft.EntityFrameworkCore;

namespace QuizApp.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddQuizServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Entity Framework
            services.AddDbContext<QuizDbContext>(options =>
                options.UseInMemoryDatabase("QuizDb"));

            // Add application services
            services.AddScoped<IQuizService, QuizService>();
            services.AddScoped<IQuestionService, QuestionService>();

            return services;
        }
    }
}
