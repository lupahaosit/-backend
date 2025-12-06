using BookmasterServer.Database;
using BookmasterServer.Model;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Repository
{
    public class ExhibitionRepository(BookmasterServerSQLDBContext bookmasterServerContext) : IExhibitionRepository
    {

        private readonly BookmasterServerSQLDBContext _bookmasterServerContext = bookmasterServerContext;

        public async Task<IQueryable<Exhibition>> GetExhibitions()
        {
            var exhibitions = _bookmasterServerContext.Exhibitions.Include(exhibition => exhibition.Books).AsQueryable();

            return exhibitions;
        }

        public async Task<Exhibition?> GetExhibitionById(string id)
        {
            var exhibitions = _bookmasterServerContext.Exhibitions.Include(exhibition => exhibition.Books).ThenInclude(book => book.Authors).AsQueryable();

            var exhibition = await exhibitions.FirstOrDefaultAsync(exhibition => exhibition.Id == id);

            return exhibition;
        }

        public async Task<Exhibition?> AddExhibition(Exhibition exhibition)
        {
            var exhibitions = _bookmasterServerContext.Exhibitions.AsQueryable();

            var isExhibitionExists = await exhibitions.AnyAsync(_exhibition => _exhibition.Id == exhibition.Id);

            if (isExhibitionExists)
                return null;

            _bookmasterServerContext.Exhibitions.Add(exhibition);
            await _bookmasterServerContext.SaveChangesAsync();

            return exhibition;
        }

        public async Task<Exhibition> UpdateExhibition(Exhibition exhibition)
        {
            _bookmasterServerContext.Exhibitions.Update(exhibition);
            await _bookmasterServerContext.SaveChangesAsync();

            return exhibition;
        }

        public async Task<Exhibition> DeleteExhibition(Exhibition exhibition)
        {
            _bookmasterServerContext.Exhibitions.Remove(exhibition);
            await _bookmasterServerContext.SaveChangesAsync();

            return exhibition;
        }
    }
}