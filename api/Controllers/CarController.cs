using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/cars")]
    public class CarController : ApiControllerBase
    {
        private readonly ICarService _service;
        public CarController(ICarService service) => _service = service;

        // Каталог з фільтрами, сортуванням і пагінацією — доступний усім
        [HttpGet]
        public async Task<ActionResult<PagedResult<CarResponseDto>>> Search([FromQuery] CarFilterDto filter) =>
            Ok(await _service.SearchAsync(filter));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CarResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [Authorize(Roles = Roles.Staff), HttpPost]
        public async Task<ActionResult<CarResponseDto>> Create(CarRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Staff), HttpPut("{id:int}")]
        public async Task<ActionResult<CarResponseDto>> Update(int id, CarRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
