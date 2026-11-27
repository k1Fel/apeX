using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/customers")]
    public class CustomerController : ApiControllerBase
    {
        private readonly ICustomerService _service;
        public CustomerController(ICustomerService service) => _service = service;

        [Authorize(Roles = Roles.Staff)] [HttpGet]
        public async Task<ActionResult<List<CustomerResponseDto>>> GetAll([FromQuery] string? search) => Ok(await _service.GetAllAsync(search));

        [Authorize(Roles = Roles.Staff)] [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [Authorize(Roles = Roles.Staff), HttpPost]
        public async Task<ActionResult<CustomerResponseDto>> Create(CustomerRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Staff), HttpPut("{id:int}")]
        public async Task<ActionResult<CustomerResponseDto>> Update(int id, CustomerRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
