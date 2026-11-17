using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Infrastructure.Repositories;

public class QuizRepository : IQuizRepository
{
    public Task<List<Quiz>> GetAllAsync() => throw new NotImplementedException();
    public Task<Quiz?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task AddAsync(Quiz quiz) => throw new NotImplementedException();
    public Task UpdateAsync(Quiz quiz) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}