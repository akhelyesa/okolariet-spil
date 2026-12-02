using OttoOdder.ContentService.Domain;
namespace OttoOdder.ContentService.Application.Interfaces

{
    public interface IInfoPageRepository
    {
        // Henter alle infopages fra databasen.
        Task<List<InfoPage>> GetAllAsync();

        // Henter en infopage fra databasen baseret på dens ID.
        Task<InfoPage?> GetByIdAsync(Guid id);

        // Gemmer en infopage i databasen.
        Task AddAsync(InfoPage infoPage);

        // Opdaterer en eksisterende infopage i databasen.
        Task UpdateAsync(InfoPage infoPage);

        // Sletter en infopage fra databasen baseret på dens ID.
        Task DeleteAsync(Guid id);

    }
}
