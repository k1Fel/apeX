using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/brands")]
    public class BrandController : ApiControllerBase
    {
        private readonly IBrandService _service;
        public BrandController(IBrandService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<BrandResponseDto>>> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BrandResponseDto>> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [Authorize(Roles = Roles.Admin), HttpPost]
        public async Task<ActionResult<BrandResponseDto>> Create(BrandRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Admin), HttpPut("{id:int}")]
        public async Task<ActionResult<BrandResponseDto>> Update(int id, BrandRequestDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [Authorize(Roles = Roles.Admin), HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
