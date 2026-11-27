using api.DTO;
using api.Exceptions;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    // Особистий кабінет: обране, покупки, тест-драйви поточного користувача
    [Route("api/me")]
    [Authorize]
    public class MeController : ApiControllerBase
    {
        private readonly IAccountService _accounts;
        private readonly IFavoriteService _favorites;
        private readonly IReportService _reports;
        private readonly ITestDriveService _testDrives;

        public MeController(IAccountService accounts, IFavoriteService favorites, IReportService reports, ITestDriveService testDrives)
        {
            _accounts = accounts;
            _favorites = favorites;
            _reports = reports;
            _testDrives = testDrives;
        }

        [HttpGet("favorites")]
        public async Task<ActionResult<List<CarResponseDto>>> Favorites() => Ok(await _favorites.GetAsync(CurrentUserId));

        [HttpPost("favorites/{carId:int}")]
        public async Task<IActionResult> AddFavorite(int carId)
        {
            await _favorites.AddAsync(CurrentUserId, carId);
            return NoContent();
        }

        [HttpDelete("favorites/{carId:int}")]
        public async Task<IActionResult> RemoveFavorite(int carId)
        {
            await _favorites.RemoveAsync(CurrentUserId, carId);
            return NoContent();
        }

        [HttpGet("history")]
        public async Task<ActionResult<CustomerHistoryDto>> History() =>
            Ok(await _reports.CustomerHistoryAsync(await CustomerIdAsync()));

        [HttpPost("test-drives")]
        public async Task<ActionResult<TestDriveResponseDto>> BookTestDrive(BookTestDriveDto dto)
        {
            var request = new TestDriveRequestDto
            {
                CarId = dto.CarId,
                CustomerId = await CustomerIdAsync(),
                EmployeeId = await _testDrives.PickFreeEmployeeAsync(dto.ScheduledAt),
                ScheduledAt = dto.ScheduledAt,
                Comment = dto.Comment
            };
            return Ok(await _testDrives.CreateAsync(request));
        }

        private async Task<int> CustomerIdAsync() =>
            await _accounts.GetCustomerIdAsync(CurrentUserId)
            ?? throw new NotFoundException("Акаунт не прив'язаний до клієнта");
    }
}
