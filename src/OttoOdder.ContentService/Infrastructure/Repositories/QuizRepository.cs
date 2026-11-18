using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;
using System.Collections.Concurrent;

namespace OttoOdder.ContentService.Infrastructure.Repositories;

// Midlertidigt til test uden DB
public class QuizRepository : IQuizRepository
{
    // ConcurrentDictionary bruges til at simulere en database, hvor quizzerne gemmes i hukommelsen. Dette er kun til testformål og bør erstattes med en rigtig database i produktionen.
    private readonly ConcurrentDictionary<Guid, Quiz> quizzes = new ();

    public Task<List<Quiz>> GetAllAsync()
    {
        var result = quizzes.Values
            .OrderBy(q => q.Title)
            .ToList();
        return Task.FromResult(result); // Returnerer en liste af quizzer sorteret efter titel.

    }

    public Task<Quiz?> GetByIdAsync(Guid id)
    {
        quizzes.TryGetValue(id, out var quiz);
        return Task.FromResult(quiz); // Returnerer quizzen med det angivne id, hvis den findes, ellers returneres null.
    }

    public Task AddAsync(Quiz quiz)
    {
        // Tjekker om quizzen allerede findes i "databasen".
        if(!quizzes.TryAdd(quiz.Id, quiz))
        {
            throw new InvalidOperationException($"Quiz med id {quiz.Id} findes allerede."); // Kaster en undtagelse, hvis quizzen allerede findes i "databasen".

        }
        return Task.CompletedTask; // Returnerer en fuldført Task, da operationen er synkron.
    }

    public Task UpdateAsync(Quiz quiz)
    {
        if(!quizzes.TryGetValue(quiz.Id, out var existingQuiz))
        {
            throw new KeyNotFoundException($"Quiz med id {quiz.Id} findes ikke."); // Kaster en undtagelse, hvis quizzen ikke findes i "databasen".
        }
        if(!quizzes.TryUpdate(quiz.Id, quiz, existingQuiz))
        {
            throw new InvalidOperationException($"Quiz med id {quiz.Id} kunne ikke opdateres."); // Kaster en undtagelse, hvis quizzen ikke kunne opdateres i "databasen".
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        if(!quizzes.TryRemove(id, out _))
        {
            throw new KeyNotFoundException($"Quiz med id {id} findes ikke."); // Kaster en undtagelse, hvis quizzen ikke findes i "databasen".
        }
        return Task.CompletedTask;
    }

    public Task<List<Quiz>> GetAllAsync() => throw new NotImplementedException();
    public Task<Quiz?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task AddAsync(Quiz quiz) => throw new NotImplementedException();
    public Task UpdateAsync(Quiz quiz) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}