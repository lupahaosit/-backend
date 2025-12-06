using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;

namespace BookmasterServer.Service
{
    public interface IExhibitionService
    {
        public Task<List<ExhibitionResponse>> GetExhibitions();

        public Task<ExhibitionDetailsResponse> GetExhibitionById(string id);

        public Task<Exhibition?> CreateExhibition(CreateExhibitionRequest createExhibitionRequest);

        public Task<Exhibition> UpdateExhibition(string id, UpdateExhibitionRequest updateExhibitionRequest);

        public Task<Exhibition> DeleteExhibition(string id);

        public void ValidateExhibitiobRequest(ExhibitionRequest exhibitionRequest);
    }
}
