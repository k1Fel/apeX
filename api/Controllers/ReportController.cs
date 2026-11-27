using api.DTO;
using api.Enums;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/reports")]
    [Authorize(Roles = Roles.Staff)]
    public class ReportController : ApiControllerBase
    {
        private readonly IReportService _service;
        public ReportController(IReportService service) => _service = service;

        [HttpGet("stock-by-brand")]
        public async Task<ActionResult<List<StockByBrandDto>>> StockByBrand() => Ok(await _service.StockByBrandAsync());

        [HttpGet("sales")]
        public async Task<ActionResult<SalesSummaryDto>> Sales([FromQuery] DateTime from, [FromQuery] DateTime to) =>
            Ok(await _service.SalesByPeriodAsync(from, to));

        [HttpGet("managers")]
        public async Task<ActionResult<List<ManagerRatingDto>>> Managers([FromQuery] DateTime? from, [FromQuery] DateTime? to) =>
            Ok(await _service.ManagerRatingAsync(from, to));

        [HttpGet("popular-brands")]
        public async Task<ActionResult<List<PopularBrandDto>>> PopularBrands([FromQuery] int top = 5) =>
            Ok(await _service.PopularBrandsAsync(top));

        [HttpGet("monthly-revenue")]
        public async Task<ActionResult<List<MonthlyRevenueDto>>> MonthlyRevenue([FromQuery] int? year) =>
            Ok(await _service.MonthlyRevenueAsync(year ?? DateTime.Now.Year));

        [HttpGet("stale-cars")]
        public async Task<ActionResult<List<StaleCarDto>>> StaleCars([FromQuery] int days = 60) =>
            Ok(await _service.StaleCarsAsync(days));

        [HttpGet("customers/{id:int}/history")]
        public async Task<ActionResult<CustomerHistoryDto>> CustomerHistory(int id) =>
            Ok(await _service.CustomerHistoryAsync(id));
    }
}
