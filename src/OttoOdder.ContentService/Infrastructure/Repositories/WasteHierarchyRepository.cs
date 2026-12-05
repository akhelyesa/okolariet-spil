using Microsoft.EntityFrameworkCore;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;
using OttoOdder.ContentService.Infrastructure.Data;

namespace OttoOdder.ContentService.Infrastructure.Repositories
{
    public class WasteHierarchyRepository : IWasteHierarchyRepository
    {
        private readonly ContentDbContext _context;

        public WasteHierarchyRepository(ContentDbContext context)
        {
            _context = context;
        }

        public Task<List<WasteHierarchy>> GetAllAsync()
        {
            return _context.WasteHierarchies
                .AsNoTracking()
                .Include(hierarchy => hierarchy.Levels)
                .ToListAsync();
        }

        public Task<WasteHierarchy?> GetByIdAsync(Guid id)
        {
            return _context.WasteHierarchies
                .AsNoTracking()
                .Include(hierarchy => hierarchy.Levels)
                .SingleOrDefaultAsync(hierarchy => hierarchy.Id == id);
        }

        public async Task AddAsync(WasteHierarchy hierarchy)
        {
            for (var index = 0; index < hierarchy.Levels.Count; index++)
            {
                hierarchy.Levels[index].StepNumber = index + 1;
                hierarchy.Levels[index].WasteHierarchyId = hierarchy.Id;
            }

            _context.WasteHierarchies.Add(hierarchy);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(WasteHierarchy hierarchy)
        {
            var existing = await _context.WasteHierarchies
                .Include(item => item.Levels)
                .SingleOrDefaultAsync(item => item.Id == hierarchy.Id);

            if (existing is null)
            {
                throw new KeyNotFoundException("Affaldshierarkiet findes ikke.");
            }

            var levelIds = hierarchy.Levels
                .Where(level => level.Id != Guid.Empty)
                .Select(level => level.Id)
                .ToList();

            if (levelIds.Distinct().Count() != levelIds.Count)
            {
                throw new ArgumentException("Samme trin-ID må kun forekomme én gang.");
            }

            foreach (var level in hierarchy.Levels)
            {
                if (level.Id != Guid.Empty &&
                    existing.Levels.All(item => item.Id != level.Id))
                {
                    throw new ArgumentException("Trinnet tilhører ikke affaldshierarkiet.");
                }
            }

            existing.Title = hierarchy.Title;
            existing.IntroText = hierarchy.IntroText;

            var levelsToDelete = existing.Levels
                .Where(level => !levelIds.Contains(level.Id))
                .ToList();

            _context.WasteHierarchyLevels.RemoveRange(levelsToDelete);

            for (var index = 0; index < hierarchy.Levels.Count; index++)
            {
                var level = hierarchy.Levels[index];
                var stepNumber = index + 1;

                if (level.Id == Guid.Empty)
                {
                    var created = new WasteHierarchyLevel(
                        existing.Id,
                        stepNumber,
                        level.Title,
                        level.SubTitleText,
                        level.Text,
                        level.Example);

                    existing.Levels.Add(created);
                    _context.WasteHierarchyLevels.Add(created);
                    continue;
                }

                var row = existing.Levels.Single(item => item.Id == level.Id);
                row.StepNumber = stepNumber;
                row.Title = level.Title;
                row.SubTitleText = level.SubTitleText;
                row.Text = level.Text;
                row.Example = level.Example;
            }

            await _context.SaveChangesAsync();
        }
    }
}