using api.Data;
using api.DTO;
using api.Enums;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface ISaleService
    {
        Task<List<SaleResponseDto>> GetAllAsync(DateTime? from, DateTime? to, int? customerId, int? employeeId);
        Task<SaleResponseDto> GetByIdAsync(int id);
        Task<SaleResponseDto> CreateAsync(CreateSaleDto dto);
        Task<SaleResponseDto> UpdateAsync(int id, UpdateSaleDto dto);
        Task DeleteAsync(int id);
    }

    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Sale> _sales;
        private readonly IRepository<Car> _cars;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<Employee> _employees;
        private readonly IRepository<TestDrive> _testDrives;

        public SaleService(ApplicationDbContext context, IRepository<Sale> sales, IRepository<Car> cars,
            IRepository<Customer> customers, IRepository<Employee> employees, IRepository<TestDrive> testDrives)
        {
            _context = context;
            _sales = sales;
            _cars = cars;
            _customers = customers;
            _employees = employees;
            _testDrives = testDrives;
        }

        public async Task<List<SaleResponseDto>> GetAllAsync(DateTime? from, DateTime? to, int? customerId, int? employeeId)
        {
            var q = _sales.Query().WithDetails();
            if (from.HasValue) q = q.Where(s => s.SaleDate >= from);
            if (to.HasValue) q = q.Where(s => s.SaleDate < to.Value.Date.AddDays(1));
            if (customerId.HasValue) q = q.Where(s => s.CustomerId == customerId);
            if (employeeId.HasValue) q = q.Where(s => s.EmployeeId == employeeId);
            return (await q.OrderByDescending(s => s.SaleDate).ToListAsync()).Select(s => s.ToDto()).ToList();
        }

        public async Task<SaleResponseDto> GetByIdAsync(int id) =>
            (await _sales.Query().WithDetails().FirstOrDefaultAsync(s => s.Id == id)
             ?? throw new NotFoundException($"Продаж #{id} не знайдено")).ToDto();

        // Продаж + зміна статусу авто + скасування його запланованих тест-драйвів — в одній транзакції
        public async Task<SaleResponseDto> CreateAsync(CreateSaleDto dto)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();

            var car = await _cars.QueryTracked().FirstOrDefaultAsync(c => c.Id == dto.CarId)
                ?? throw new NotFoundException($"Авто #{dto.CarId} не знайдено");
            if (car.Status == CarStatus.Sold)
                throw new BusinessRuleException("Це авто вже продано");
            if (!await _customers.ExistsAsync(dto.CustomerId))
                throw new NotFoundException($"Клієнта #{dto.CustomerId} не знайдено");
            if (!await _employees.ExistsAsync(dto.EmployeeId))
                throw new NotFoundException($"Працівника #{dto.EmployeeId} не знайдено");

            var sale = new Sale
            {
                CarId = car.Id,
                CustomerId = dto.CustomerId,
                EmployeeId = dto.EmployeeId,
                FinalPrice = dto.FinalPrice ?? car.Price,
                PaymentMethod = dto.PaymentMethod,
                SaleDate = dto.SaleDate ?? DateTime.Now
            };
            _context.Sales.Add(sale);
            car.Status = CarStatus.Sold;

            var planned = await _testDrives.QueryTracked()
                .Where(t => t.CarId == car.Id && t.Status == TestDriveStatus.Planned).ToListAsync();
            planned.ForEach(t => t.Status = TestDriveStatus.Cancelled);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return await GetByIdAsync(sale.Id);
        }

        public async Task<SaleResponseDto> UpdateAsync(int id, UpdateSaleDto dto)
        {
            var sale = await _sales.GetByIdAsync(id) ?? throw new NotFoundException($"Продаж #{id} не знайдено");
            if (!await _employees.ExistsAsync(dto.EmployeeId))
                throw new NotFoundException($"Працівника #{dto.EmployeeId} не знайдено");

            sale.EmployeeId = dto.EmployeeId;
            sale.FinalPrice = dto.FinalPrice;
            sale.PaymentMethod = dto.PaymentMethod;
            sale.SaleDate = dto.SaleDate;
            await _sales.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        // Скасування продажу: авто повертається в наявність
        public async Task DeleteAsync(int id)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();

            var sale = await _sales.QueryTracked().Include(s => s.Car).FirstOrDefaultAsync(s => s.Id == id)
                ?? throw new NotFoundException($"Продаж #{id} не знайдено");
            sale.Car!.Status = CarStatus.Available;
            _context.Sales.Remove(sale);

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
    }
}
