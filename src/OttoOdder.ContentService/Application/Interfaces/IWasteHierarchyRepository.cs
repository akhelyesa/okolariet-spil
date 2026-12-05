using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Interfaces
{
    public interface IWasteHierarchyRepository
    {
        Task<List<WasteHierarchy>> GetAllAsync();

        Task<WasteHierarchy?> GetByIdAsync(Guid id);

        Task AddAsync(WasteHierarchy hierarchy);

        Task UpdateAsync(WasteHierarchy hierarchy);
    }
}

