using BookmasterServer.Config;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Service
{
    public class ExhibitionService(IExhibitionRepository exhibitionRepository, IBookRepository bookRepository) : IDisposable, IExhibitionService
    {
        private readonly IExhibitionRepository _exhibitionRepository = exhibitionRepository;
        private readonly IBookRepository _bookRepository = bookRepository;

        public void Dispose() { }

        public async Task<List<ExhibitionResponse>> GetExhibitions()
        {
            var exhibitions = await _exhibitionRepository.GetExhibitions();

            var exhibitionsResponse = await exhibitions.Select(exhibition => new ExhibitionResponse(exhibition)).ToListAsync();

            return exhibitionsResponse;
        }

        public async Task<ExhibitionDetailsResponse> GetExhibitionById(string id)
        {
            var exhibition = await _exhibitionRepository.GetExhibitionById(id) ?? throw new NotFoundServiceException($"Выставка с идентификатором {id} не найдена");

            var exhibitionDetailsResponse = new ExhibitionDetailsResponse(exhibition);

            return exhibitionDetailsResponse;
        }

        public async Task<Exhibition?> CreateExhibition(CreateExhibitionRequest createExhibitionRequest)
        {
            ValidateExhibitiobRequest((ExhibitionRequest)createExhibitionRequest);

            var books = new List<Book>();
            foreach (string bookId in createExhibitionRequest.bookIds)
            {
                var book = await _bookRepository.GetBookById(bookId) ?? throw new NotFoundServiceException($"Книга с идентификатором {bookId} не найдена");
                books.Add(book);
            }

            var exhibition = new Exhibition
            {
                Id = Guid.NewGuid().ToString(),
                Name = createExhibitionRequest.name,
                Books = books,
            };

            var createdExhibition = await _exhibitionRepository.AddExhibition(exhibition);

            return createdExhibition ?? throw new ConflictServiceException("Выставка с таким идентификатором уже создана");
        }

        public async Task<Exhibition> UpdateExhibition(string id, UpdateExhibitionRequest updateExhibitionRequest)
        {
            ValidateExhibitiobRequest((ExhibitionRequest)updateExhibitionRequest);

            var exhibition = await _exhibitionRepository.GetExhibitionById(id) ?? throw new NotFoundServiceException($"Выставка с идентификатором {id} не найдена");

            var books = new List<Book>();
            foreach (string bookId in updateExhibitionRequest.bookIds)
            {
                var book = await _bookRepository.GetBookById(bookId) ?? throw new NotFoundServiceException($"Книга с идентификатором {bookId} не найдена");
                books.Add(book);
            }

            exhibition.Name = updateExhibitionRequest.name;
            exhibition.Books = books;

            var updatedExhibition = await _exhibitionRepository.UpdateExhibition(exhibition);

            return updatedExhibition;
        }

        public async Task<Exhibition> DeleteExhibition(string id)
        {
            var exhibition = await _exhibitionRepository.GetExhibitionById(id) ?? throw new NotFoundServiceException($"Выставка с идентификатором {id} не найдена");

            var deletedExhibition = await _exhibitionRepository.DeleteExhibition(exhibition);

            return deletedExhibition;
        }

        public void ValidateExhibitiobRequest(ExhibitionRequest exhibitionRequest)
        {
            if (string.IsNullOrWhiteSpace(exhibitionRequest.name))
                throw new ValidationServiceException("Требуется ввести название выставки", "name");

            if (exhibitionRequest.bookIds.Count == 0)
                throw new ValidationServiceException("Требуется ввести идентификаторы книг", "bookIds");

            if (exhibitionRequest.bookIds.Count > 10)
                throw new ValidationServiceException("Нельзя добавить более 10 книг", "bookIds");
        }
    }
}
