using Domain.DTO;
using Domain.Exceptions;
using Domain.Interfaces;
using Infrastructure.EF;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {

        private readonly IReceiptDocumentRepository _repository;

        public DocumentsController(IReceiptDocumentRepository repository)
        {
            _repository = repository;
        }
        [HttpGet("test")]
        public async Task<IActionResult> Test(AppDbContext context)
        {
            var document = new Domain.Entities.ReceiptDocumentEntity("aaaa", DateOnly.FromDateTime(DateTime.Today));
            context.ReceiptDocuments.Add(document);
            return Ok();
        }
        [HttpGet("document")]
        public async Task<IActionResult> GetById([FromQuery] Guid id, CancellationToken token)
        {
            try
            {
                var document = await _repository.GetByIdAsync(id, token);
                return Ok(new DocumentLongResponse(
                    document.Id,
                    document.Number,
                    document.Date, document.ReceiptResources.Select(e =>
                        new ReceiptResourcesResponse(e.Id, e.Resource.Name, e.MeasureUnit.Name, e.Amount))
                        )
                    );
            }
            catch (ReceiptDocumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll(CancellationToken token)
        {
            try
            {
                var documents = await _repository.GetAllAsync(token);
                return Ok(documents.Select(e =>
                    new DocumentShortResponse(e.Id, e.Number, e.Date, e.ReceiptResources.Count)
                    ));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateDocument([FromBody] DocumentRequest request, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(request.number))
            {
                return BadRequest("Номер документа должен быть заполнен");
            }
            try
            {
                var exists = await _repository.IsExistsByNumber(request.number, token);
                if (exists)
                {
                    return Conflict("Документ уже существует!");
                }
                await _repository.AddWithResourcesAsync(
                    request.number,
                    DateOnly.FromDateTime(DateTime.Today),
                    request.resources?.Select(e =>
                        (e.amount, e.measureUnitId, e.resourceId)).ToList(),
                    token);
                return Ok();

            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteDocument([FromBody] Guid id, CancellationToken token)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Идентификатор не может быть пустым");
            }
            try
            {
                await _repository.DeleteByIdAsync(id, token);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPut("edit")]
        public async Task<IActionResult> UpdateReceiptDocument(
            [FromBody] ReceiptDocumentEditDto documentDto, CancellationToken token)
        {
            try
            {
                await _repository.EditWithResourcesAsync(documentDto, token);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPost("filter")]
        public async Task<IActionResult> FilterDocuments([FromBody] FilterDocumentDto request, CancellationToken token)
        {
            try
            {
                var documents = await _repository.FilterDocumentsAsync(
                    request.documents,
                    request.resources,
                    request.measureUnits,
                    request.start,
                    request.end,
                    token);
                return Ok(documents.Select(e =>
                    new DocumentShortResponse(e.Id, e.Number, e.Date, e.ReceiptResources.Count)
                    ));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }

    }
    public record DocumentShortResponse(Guid id, string number, DateOnly date, int positionAmount);
    public record ReceiptResourcesResponse(Guid id, string name, string unitName, int amount);
    public record DocumentLongResponse(Guid id, string number, DateOnly date, IEnumerable<ReceiptResourcesResponse> resources);
    public record DocumentRequest(string number, List<ReceiptResourcesRequest> resources);
    public record ReceiptResourcesRequest(Guid resourceId, Guid measureUnitId, int amount);
}
