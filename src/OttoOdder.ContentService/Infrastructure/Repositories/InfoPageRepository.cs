using Microsoft.EntityFrameworkCore;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;
using OttoOdder.ContentService.Infrastructure.Data;

namespace OttoOdder.ContentService.Infrastructure.Repositories
{
    public class InfoPageRepository : IInfoPageRepository
    {
        private readonly ContentDbContext _context;
        public InfoPageRepository(ContentDbContext context)
        {
            _context = context;
        }
        public Task<List<InfoPage>> GetAllAsync()
        {
            // AsNoTracking betyder, at rækkerne kun læses og ikke følges for ændringer.
            return _context.InfoPages
                .AsNoTracking()
                .OrderBy(i => i.Title)
                .ToListAsync();
        }

        public Task<InfoPage?> GetByIdAsync(Guid id)
        {
            return _context.InfoPages
                .AsNoTracking()
                .SingleOrDefaultAsync(i => i.Id == id);
        }

        public async Task AddAsync(InfoPage infoPage)
        {
            _context.InfoPages.Add(infoPage);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(InfoPage infoPage)
        {
            var existing = await _context.InfoPages
                .SingleOrDefaultAsync(i => i.Id == infoPage.Id);
            if (existing is null)
            {
                throw new KeyNotFoundException("Infosiden findes ikke.");
            }
            existing.Title = infoPage.Title;
            existing.Text = infoPage.Text;
            existing.ImageUrl = infoPage.ImageUrl;
            existing.ButtonText = infoPage.ButtonText;
            existing.QuizId = infoPage.QuizId;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var infopage = await _context.InfoPages
                .SingleOrDefaultAsync(i => i.Id == id);
            if (infopage is null)
            {
                throw new KeyNotFoundException("Infosiden findes ikke.");
            }
            _context.InfoPages.Remove(infopage);
            await _context.SaveChangesAsync();
        }

    }
}
