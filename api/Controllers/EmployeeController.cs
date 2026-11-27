using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/employees")]
    public class EmployeeController : ApiControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service) => _service = service;

        [Authorize(Roles = Roles.Staff)] [HttpGet]
        public async Task<ActionResult<List<EmployeeResponseDto>>> GetAll() => Ok(await _service.GetAllAsync());

        [Authorize(Roles = Roles.Staff)] [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [Authorize(Roles = Roles.Admin), HttpPost]
        public async Task<ActionResult<EmployeeResponseDto>> Create(EmployeeRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Admin), HttpPut("{id:int}")]
        public async Task<ActionResult<EmployeeResponseDto>> Update(int id, EmployeeRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
