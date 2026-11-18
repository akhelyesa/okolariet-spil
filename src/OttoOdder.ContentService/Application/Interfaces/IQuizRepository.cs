using OttoOdder.ContentService.Domain;
namespace OttoOdder.ContentService.Application.Interfaces;

public interface IQuizRepository
{
    // Dette er en metode, der henter alle quizzer fra databasen. Den returnerer en liste af Quiz-objekter.
    Task<List<Quiz>> GetAllAsync();

    // Dette er en metode, der henter en quiz baseret på dens unikke identifikator (id). Den returnerer et Quiz-objekt, hvis det findes, ellers returnerer den null.
    Task<Quiz?> GetByIdAsync(Guid id);

    // Dette er en metode, der tilføjer en ny quiz til databasen. Den tager et Quiz-objekt som parameter og returnerer en Task, der repræsenterer den asynkrone operation.
    Task AddAsync(Quiz quiz);

    // Dette er en metode, der opdaterer en eksisterende quiz i databasen. Den tager et Quiz-objekt som parameter og returnerer en Task, der repræsenterer den asynkrone operation.
    Task UpdateAsync(Quiz quiz);

    // Dette er en metode, der sletter en quiz fra databasen baseret på dens unikke identifikator (id). Den returnerer en Task, der repræsenterer den asynkrone operation.
    Task DeleteAsync(Guid id);
}
