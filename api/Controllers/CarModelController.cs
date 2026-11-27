using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/models")]
    public class CarModelController : ApiControllerBase
    {
        private readonly ICarModelService _service;
        public CarModelController(ICarModelService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<CarModelResponseDto>>> GetAll([FromQuery] int? brandId) => Ok(await _service.GetAllAsync(brandId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CarModelResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [Authorize(Roles = Roles.Admin), HttpPost]
        public async Task<ActionResult<CarModelResponseDto>> Create(CarModelRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Admin), HttpPut("{id:int}")]
        public async Task<ActionResult<CarModelResponseDto>> Update(int id, CarModelRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
