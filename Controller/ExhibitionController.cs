using BookmasterServer.Config;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controller
{
    [Route("api/exhibitions")]
    [ApiController]
    public class ExhibitionController(IExhibitionService exhibitionService) : ControllerBase
    {
        private readonly IExhibitionService _exhibitionService = exhibitionService;

        // Получить все выставки
        // GET /api/exhibitions
        // Пример запроса: GET /api/exhibitions
        [HttpGet]
        public async Task<ActionResult<ExhibitionResponse>> GetExhibitions()
        {
            var exhibitions = await _exhibitionService.GetExhibitions();

            return Ok(exhibitions); // Список выставок
        }

        // Получить полные данные о выставке
        // GET /api/exhibitions/{id}
        // Пример запроса: GET /api/exhibitions/1
        [HttpGet("{id}")]
        public async Task<ActionResult<ExhibitionDetailsResponse>> GetExhibitionById(
            [FromRoute] string id)
        {
            try
            {
                var exhibition = await _exhibitionService.GetExhibitionById(id);

                return Ok(exhibition); // Полная информация о выставке
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Создать новую выставку
        // POST /api/exhibitions
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Exhibition>> CreateExhibition(
            [FromBody] CreateExhibitionRequest createExhibitionRequest)
        {
            try
            {
                var createdExhibition = await _exhibitionService.CreateExhibition(createExhibitionRequest);

                return CreatedAtAction(nameof(GetExhibitionById), new { id = createdExhibition.Id }, createdExhibition); // Выставка создана
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные выставки");
                return BadRequest(ModelState);
            }
            catch (NotFoundServiceException exception)
            {
                return Conflict(new ErrorResponse(exception.Message));
            }
            catch (ConflictServiceException exception)
            {
                return Conflict(new ErrorResponse(exception.Message));
            }
        }

        // Обновить данные выставки
        // PUT /api/exhibitions/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<Exhibition>> UpdateExhibition(
            [FromRoute] string id,
            [FromBody] UpdateExhibitionRequest updateExhibitionRequest)
        {
            try
            {
                var updatedExhibition = await _exhibitionService.UpdateExhibition(id, updateExhibitionRequest);

                return Ok(updatedExhibition); // Данные выставки обновлены
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные выставки");
                return BadRequest(ModelState);
            }
        }

        // Удалить выставку
        // DELETE /api/exhibitions/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult<Exhibition>> DeleteExhibition(
            [FromRoute] string id)
        {
            try
            {
                var deletedExhibition = await _exhibitionService.DeleteExhibition(id);

                return Ok(deletedExhibition); // Выставка удалена
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }
    }
}
