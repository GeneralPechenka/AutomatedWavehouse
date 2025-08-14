using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.EF.Repositories;
using Domain.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using System.Reflection.Metadata.Ecma335;
using Domain.Entities;
namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceRepository _repository;

        public ResourcesController(IResourceRepository repository)
        {
            _repository = repository;
        }
        [HttpGet("resource")]
        public async Task<IActionResult> GetResource([FromQuery] Guid id, CancellationToken token) 
        {
            try
            {
                var resource = await _repository.GetByIdWithAmountAsync(id, token);
                var res = new { 
                    id= resource.Id,
                    name= resource.Name,
                    state = resource.State,
                    unitName=resource.UnitName,
                    amount=resource.Amount
                };
                return Ok(res);
            }
            catch(ResourceException ex)
            {
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
            catch (Exception) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveResources(CancellationToken token)
        {
            try
            {
                var resources = await _repository.GetByStateWithAmountAsync(StateEnum.Active,token);
                //var resources = await _repository.GetByStateAsync(StateEnum.Active, token);
                return Ok(resources.Select(e =>
                    new ResourceAmountResponse(e.Id, e.Name, e.UnitName,e.Amount))
                    );
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("archive")]
        public async Task<IActionResult> GetArchiveResources(CancellationToken token)
        {
            try
            {
                try
                {
                    var resources = await _repository.GetByStateWithAmountAsync(StateEnum.Archive, token);
                    //var resources = await _repository.GetByStateAsync(StateEnum.Active, token);
                    return Ok(resources.Select(e =>
                        new ResourceAmountResponse(e.Id, e.Name, e.UnitName, e.Amount))
                        );
                }
                catch (Exception)
                {
                    return StatusCode(503, "Произошла какая-то ошибка на сервере");
                }
            }
            catch (Exception)
            {
                return StatusCode(503, "Произошла какая-то ошибка на сервере");
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateResource(
            [FromBody] ResourceRequest request, 
            IMeasureUnitRepository urep,
            CancellationToken token)
        {
            try
            {
                var unit = await urep.GetByIdAsync(request.measureUnitId, token);
                if (unit.State == StateEnum.Archive)
                {
                    return BadRequest("Невозможно поменять на единицу измерения из архива");
                }
                await _repository.AddAsync(request.name, request.measureUnitId, token);
                return StatusCode(201, "Ресурс успешно создан!");
            }
            catch(MeasureUnitException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, ex.Message);
            }
            catch(ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(ResourceException ex)
            {
                return StatusCode(409, ex.Message);
            }
            catch(Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteResource([FromBody] Guid id, CancellationToken token)
        {
            if(id==Guid.Empty)
            {
                return BadRequest("Не указан идентификатор ресурса.");
            }
            try
            {
                var existsRelations = await _repository.CanDeleteAsync(id, token);
                if(!existsRelations)
                {
                    return StatusCode(StatusCodes.Status409Conflict, "Ресурс нельзя удалить");
                }
                var result = await _repository.DeleteByIdAsync(id, token);
                if (result == 0)
                    return StatusCode(StatusCodes.Status409Conflict, "Такого ресурса не существует");
                else
                    return Ok(StatusCodes.Status204NoContent);
            }
            catch(ResourceException ex)
            {
                return StatusCode(409, ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateResource([FromBody] ResourceRequest request,IMeasureUnitRepository urep,CancellationToken token)
        {
            try
            {
                var unit = await urep.GetByIdAsync(request.measureUnitId,token);
                if (unit.State==StateEnum.Archive)
                {
                    return BadRequest("Невозможно поменять на единицу измерения из архива");
                }
                var resource = new ResourceEntity(request.name, StateEnum.Active, request.measureUnitId)
                {
                    Id = request.id,
                };
                await _repository.UpdateAsync(resource, token);
                return Ok();
            }
            catch (MeasureUnitException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPut("to-archive")]
        public async Task<IActionResult> ToArchive([FromBody] Guid id, CancellationToken token)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Не указан идентификатор ресурса");
            }
            try
            {
                await _repository.ChangeStateAsync(id, StateEnum.Archive, token);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPut("to-active")]
        public async Task<IActionResult> ToActive([FromBody] Guid id, CancellationToken token)
        {
            if(id==Guid.Empty)
            {
                return BadRequest("Не указан идентификатор ресурса");
            }
            try
            {
                await _repository.ChangeStateAsync(id, StateEnum.Active, token);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpGet("resource-unit")]
        public async Task<IActionResult> GetResouresWithPossibleUnits(CancellationToken token)
        {
            try
            {
                var result = await _repository.GetActiveWithMeasureUnitAsync(token);
                return Ok(result.Select(e=>new
                {
                    id=e.Id,
                    name= e.Name,
                    measureUnitId=e.MeasureUnitId,
                    measureUnitName=e.MeasureUnit.Name
                }));
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPost("filter")]
        public async Task<IActionResult> Filter([FromBody] List<Guid>? measureUnits, CancellationToken token)
        {
            try
            {
                var result = await _repository.FilterByMeasureUnitsAsync(measureUnits, token);
                return Ok(result.Select(r=> 
                new ResourceAmountResponse(
                    r.Id, r.Name, 
                    r.MeasureUnit.Name,
                    r.ReceiptResources.Sum(r=>r.Amount))));
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже.");
                throw;
            }
        }
    }
    public record ResourceRequest(Guid id, string name, Guid measureUnitId);
    public record ResourceResponse(Guid id, string name, string unitName);
    public record ResourceAmountResponse(Guid id, string name, string unitName, int amount);
}
