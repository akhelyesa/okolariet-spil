using OttoOdder.Web.Components.Features.PlayQuiz.Models;

namespace OttoOdder.Web.Components.Features.PlayQuiz;

public interface IPlayQuizService
{
    Task<List<QuizDetail>> GetAllAsync();
    Task<QuizDetail?> GetByIdAsync(Guid id);
}