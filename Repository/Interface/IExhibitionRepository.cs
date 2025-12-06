using BookmasterServer.Model;

namespace BookmasterServer.Repository
{
    public interface IExhibitionRepository
    {
        public Task<IQueryable<Exhibition>> GetExhibitions();

        public Task<Exhibition?> GetExhibitionById(string id);

        public Task<Exhibition?> AddExhibition(Exhibition exhibition);

        public Task<Exhibition> UpdateExhibition(Exhibition exhibition);

        public Task<Exhibition> DeleteExhibition(Exhibition exhibition);
    }
}