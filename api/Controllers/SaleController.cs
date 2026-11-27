using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/sales")]
    [Authorize(Roles = Roles.Staff)]
    public class SaleController : ApiControllerBase
    {
        private readonly ISaleService _service;
        public SaleController(ISaleService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<SaleResponseDto>>> GetAll(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int? customerId, [FromQuery] int? employeeId) =>
            Ok(await _service.GetAllAsync(from, to, customerId, employeeId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SaleResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<SaleResponseDto>> Create(CreateSaleDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SaleResponseDto>> Update(int id, UpdateSaleDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
