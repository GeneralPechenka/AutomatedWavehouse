using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitsController : ControllerBase
    {
        private readonly IMeasureUnitRepository _repository;

        public UnitsController(IMeasureUnitRepository repository)
        {
            _repository = repository;
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUnits(CancellationToken token)
        {
            try
            {
                
                var result = await _repository.GetAllAsync(token);
                return Ok(result.Select(r=> new MeasureUnitResponse(r.Id, r.Name)));
            }
            catch (Exception ex) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "На сервере произошла какая-то ошибка. Попробуйте позже.");
            }
        }
        [HttpGet("unit")]
        public async Task<IActionResult> GetUnit([FromQuery] Guid id, CancellationToken token)
        {
            try
            {
                var res = await _repository.GetByIdAsync(id, token);
                return Ok(new {id= res.Id, name=res.Name, state=res.State});
            }
            catch(MeasureUnitException ex) 
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }

        }
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveUnits(CancellationToken token)
        {
            try
            {
                var units = await _repository.GetByStateAsync(Domain.Enums.StateEnum.Active, token);
                return Ok(
                    units.Select(e =>
                    new MeasureUnitResponse(e.Id, e.Name)
                    ));
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }

        }
        [HttpGet("archive")]
        public async Task<IActionResult> GetArchiveUnits(CancellationToken token)
        {
            try
            {
                var units = await _repository.GetByStateAsync(Domain.Enums.StateEnum.Archive, token);
                return Ok(
                    units.Select(e =>
                    new MeasureUnitResponse(e.Id, e.Name)
                    ));
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> AddMeasureUnit([FromBody] MeasureUnitRequest request,CancellationToken token)
        {
            if(string.IsNullOrWhiteSpace(request.name))
            {
                return BadRequest("Не указано название единицы измерения");
            }
            try
            {
                await _repository.AddAsync(request.name, Domain.Enums.StateEnum.Active, token);
                return Ok();
            }
            catch(ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch(MeasureUnitException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict,ex.Message);
            }
            catch (Exception) 
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteMeasureUnit([FromBody] Guid id, CancellationToken token)
        {
            if (id == Guid.Empty) 
            {
                return BadRequest("Не указан идентификатор единицы измерения");
            }
            try
            {
                await _repository.DeleteByIdAsync(id, token);
                return Ok();
            }
            catch(MeasureUnitException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict,ex.Message);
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
                return BadRequest("Не указан идентификатор единицы измерения");
            }
            try
            {
                await _repository.ChangeStateAsync(id,Domain.Enums.StateEnum.Archive,token);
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
            if (id == Guid.Empty)
            {
                return BadRequest("Не указан идентификатор единицы измерения");
            }
            try
            {
                await _repository.ChangeStateAsync(id, Domain.Enums.StateEnum.Active, token);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500, "На сервере произошла какая-то ошибка. Попробуйте позже");
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMeasureUnit([FromBody] MeasureUnitRequest request, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(request.name))
            {
                return BadRequest("Должна быть указана единица измерения");
            }
            try
            {
                var unit = await _repository.GetByIdAsync(request.id, token);
                unit.Name = request.name;
                await _repository.UpdateAsync(unit, token);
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
    }
    public record MeasureUnitRequest(Guid id,string name);
    public record MeasureUnitResponse(Guid id, string name);
}
