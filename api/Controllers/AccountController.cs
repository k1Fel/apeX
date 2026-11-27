using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/account")]
    public class AccountController : ApiControllerBase
    {
        private readonly IAccountService _service;
        public AccountController(IAccountService service) => _service = service;

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto) => Ok(await _service.RegisterAsync(dto));

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto) => Ok(await _service.LoginAsync(dto));

        [HttpPost("refresh")]
        public async Task<ActionResult<TokenPairDto>> Refresh(RefreshRequestDto dto) => Ok(await _service.RefreshAsync(dto.RefreshToken));

        [Authorize, HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshRequestDto dto)
        {
            await _service.RevokeAsync(dto.RefreshToken);
            return NoContent();
        }

        [Authorize, HttpGet("profile")]
        public async Task<ActionResult<AccountResponseDto>> Profile() => Ok(await _service.GetByIdAsync(CurrentUserId));

        [Authorize(Roles = Roles.Admin), HttpGet("users")]
        public async Task<ActionResult<List<AccountResponseDto>>> Users() => Ok(await _service.GetAllAsync());

        [Authorize(Roles = Roles.Admin), HttpPatch("users/{id:int}/role")]
        public async Task<ActionResult<AccountResponseDto>> UpdateRole(int id, UpdateRoleDto dto) =>
            Ok(await _service.UpdateRoleAsync(CurrentUserId, id, dto.Role));

        [Authorize(Roles = Roles.Admin), HttpDelete("users/{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _service.DeleteAsync(CurrentUserId, id);
            return NoContent();
        }
    }
}
