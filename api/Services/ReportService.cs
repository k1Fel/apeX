using api.Data;
using api.DTO;
using api.Enums;
using api.Exceptions;
using api.Mappers;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    // Інформаційно-пошукові запити (розділ 4.3.3 КР). SQL-аналоги — у db/queries.sql
    public interface IReportService
    {
        Task<List<StockByBrandDto>> StockByBrandAsync();
        Task<SalesSummaryDto> SalesByPeriodAsync(DateTime from, DateTime to);
        Task<List<ManagerRatingDto>> ManagerRatingAsync(DateTime? from, DateTime? to);
        Task<List<PopularBrandDto>> PopularBrandsAsync(int top);
        Task<List<MonthlyRevenueDto>> MonthlyRevenueAsync(int year);
        Task<List<StaleCarDto>> StaleCarsAsync(int days);
        Task<CustomerHistoryDto> CustomerHistoryAsync(int customerId);
    }

    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _db;

        public ReportService(ApplicationDbContext db) => _db = db;

        // 1. Наявність авто по марках
        public async Task<List<StockByBrandDto>> StockByBrandAsync() =>
            await _db.Cars.AsNoTracking()
                .Where(c => c.Status == CarStatus.Available)
                .GroupBy(c => c.CarModel!.Brand!.Name)
                .Select(g => new { Brand = g.Key, Count = g.Count(), Min = g.Min(c => c.Price), Avg = g.Average(c => c.Price), Max = g.Max(c => c.Price) })
                .OrderByDescending(x => x.Count)
                .Select(x => new StockByBrandDto(x.Brand, x.Count, x.Min, Math.Round(x.Avg, 2), x.Max))
                .ToListAsync();

        // 2. Продажі за період
        public async Task<SalesSummaryDto> SalesByPeriodAsync(DateTime from, DateTime to)
        {
            if (from > to) throw new BusinessRuleException("Початок періоду пізніше за кінець");
            var end = to.Date.AddDays(1);
            var sales = await _db.Sales.AsNoTracking().WithDetails()
                .Where(s => s.SaleDate >= from.Date && s.SaleDate < end)
                .OrderBy(s => s.SaleDate)
                .ToListAsync();
            var revenue = sales.Sum(s => s.FinalPrice);
            return new SalesSummaryDto(from.Date, to.Date, sales.Count, revenue,
                sales.Count == 0 ? 0 : Math.Round(revenue / sales.Count, 2),
                sales.Select(s => s.ToDto()).ToList());
        }

        // 3. Рейтинг менеджерів за виручкою
        public async Task<List<ManagerRatingDto>> ManagerRatingAsync(DateTime? from, DateTime? to)
        {
            var start = from?.Date ?? DateTime.MinValue;
            var end = to?.Date.AddDays(1) ?? DateTime.MaxValue;
            return await _db.Employees.AsNoTracking()
                .Select(e => new
                {
                    e.Id, e.FullName, e.Position,
                    SalesCount = e.Sales.Count(s => s.SaleDate >= start && s.SaleDate < end),
                    Revenue = e.Sales.Where(s => s.SaleDate >= start && s.SaleDate < end).Sum(s => (decimal?)s.FinalPrice) ?? 0,
                    Drives = e.TestDrives.Count(t => t.Status == TestDriveStatus.Done && t.ScheduledAt >= start && t.ScheduledAt < end)
                })
                .OrderByDescending(x => x.Revenue)
                .Select(x => new ManagerRatingDto(x.Id, x.FullName, x.Position, x.SalesCount, x.Revenue, x.Drives))
                .ToListAsync();
        }

        // 4. Найпопулярніші марки
        public async Task<List<PopularBrandDto>> PopularBrandsAsync(int top) =>
            await _db.Sales.AsNoTracking()
                .GroupBy(s => s.Car!.CarModel!.Brand!.Name)
                .Select(g => new { Brand = g.Key, Count = g.Count(), Revenue = g.Sum(s => s.FinalPrice) })
                .OrderByDescending(x => x.Count).ThenByDescending(x => x.Revenue)
                .Take(top)
                .Select(x => new PopularBrandDto(x.Brand, x.Count, x.Revenue))
                .ToListAsync();

        // 5. Виручка по місяцях
        public async Task<List<MonthlyRevenueDto>> MonthlyRevenueAsync(int year) =>
            await _db.Sales.AsNoTracking()
                .Where(s => s.SaleDate.Year == year)
                .GroupBy(s => s.SaleDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count(), Revenue = g.Sum(s => s.FinalPrice) })
                .OrderBy(x => x.Month)
                .Select(x => new MonthlyRevenueDto(year, x.Month, x.Count, x.Revenue))
                .ToListAsync();

        // 6. Авто, що довго стоять на складі
        public async Task<List<StaleCarDto>> StaleCarsAsync(int days)
        {
            var border = DateTime.Now.Date.AddDays(-days);
            var cars = await _db.Cars.AsNoTracking().WithDetails()
                .Where(c => c.Status != CarStatus.Sold && c.ArrivalDate <= border)
                .OrderBy(c => c.ArrivalDate)
                .ToListAsync();
            return cars.Select(c => new StaleCarDto(c.Id, c.Title(), c.Vin, c.Price, c.ArrivalDate,
                (DateTime.Now.Date - c.ArrivalDate.Date).Days)).ToList();
        }

        // 7. Історія клієнта: покупки + тест-драйви
        public async Task<CustomerHistoryDto> CustomerHistoryAsync(int customerId)
        {
            var customer = await _db.Customers.AsNoTracking().Include(c => c.Sales)
                .FirstOrDefaultAsync(c => c.Id == customerId)
                ?? throw new NotFoundException($"Клієнта #{customerId} не знайдено");

            var sales = await _db.Sales.AsNoTracking().WithDetails()
                .Where(s => s.CustomerId == customerId).OrderByDescending(s => s.SaleDate).ToListAsync();
            var drives = await _db.TestDrives.AsNoTracking().WithDetails()
                .Where(t => t.CustomerId == customerId).OrderByDescending(t => t.ScheduledAt).ToListAsync();

            return new CustomerHistoryDto(customer.ToDto(), sales.Sum(s => s.FinalPrice),
                sales.Select(s => s.ToDto()).ToList(), drives.Select(t => t.ToDto()).ToList());
        }
    }
}
