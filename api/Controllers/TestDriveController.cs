using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/test-drives")]
    [Authorize(Roles = Roles.Staff)]
    public class TestDriveController : ApiControllerBase
    {
        private readonly ITestDriveService _service;
        public TestDriveController(ITestDriveService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<TestDriveResponseDto>>> GetAll(
            [FromQuery] DateTime? date, [FromQuery] TestDriveStatus? status, [FromQuery] int? customerId, [FromQuery] int? employeeId) =>
            Ok(await _service.GetAllAsync(date, status, customerId, employeeId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TestDriveResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<TestDriveResponseDto>> Create(TestDriveRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TestDriveResponseDto>> Update(int id, TestDriveRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [HttpPatch("{id:int}/status")]
        public async Task<ActionResult<TestDriveResponseDto>> UpdateStatus(int id, UpdateTestDriveStatusDto dto) =>
            Ok(await _service.UpdateStatusAsync(id, dto));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
