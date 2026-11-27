using api.DTO;
using api.Enums;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface ITestDriveService
    {
        Task<List<TestDriveResponseDto>> GetAllAsync(DateTime? date, TestDriveStatus? status, int? customerId, int? employeeId);
        Task<TestDriveResponseDto> GetByIdAsync(int id);
        Task<TestDriveResponseDto> CreateAsync(TestDriveRequestDto dto);
        Task<TestDriveResponseDto> UpdateAsync(int id, TestDriveRequestDto dto);
        Task<TestDriveResponseDto> UpdateStatusAsync(int id, UpdateTestDriveStatusDto dto);
        Task DeleteAsync(int id);
        Task<int> PickFreeEmployeeAsync(DateTime at);
    }

    public class TestDriveService : ITestDriveService
    {
        // Тривалість одного тест-драйву: перетин інтервалів заборонено
        public static readonly TimeSpan Slot = TimeSpan.FromHours(1);

        private readonly IRepository<TestDrive> _testDrives;
        private readonly IRepository<Car> _cars;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<Employee> _employees;

        public TestDriveService(IRepository<TestDrive> testDrives, IRepository<Car> cars,
            IRepository<Customer> customers, IRepository<Employee> employees)
        {
            _testDrives = testDrives;
            _cars = cars;
            _customers = customers;
            _employees = employees;
        }

        public async Task<List<TestDriveResponseDto>> GetAllAsync(DateTime? date, TestDriveStatus? status, int? customerId, int? employeeId)
        {
            var q = _testDrives.Query().WithDetails();
            if (date.HasValue)
            {
                var d = date.Value.Date;
                q = q.Where(t => t.ScheduledAt >= d && t.ScheduledAt < d.AddDays(1));
            }
            if (status.HasValue) q = q.Where(t => t.Status == status);
            if (customerId.HasValue) q = q.Where(t => t.CustomerId == customerId);
            if (employeeId.HasValue) q = q.Where(t => t.EmployeeId == employeeId);
            return (await q.OrderBy(t => t.ScheduledAt).ToListAsync()).Select(t => t.ToDto()).ToList();
        }

        public async Task<TestDriveResponseDto> GetByIdAsync(int id) =>
            (await _testDrives.Query().WithDetails().FirstOrDefaultAsync(t => t.Id == id)
             ?? throw new NotFoundException($"Тест-драйв #{id} не знайдено")).ToDto();

        public async Task<TestDriveResponseDto> CreateAsync(TestDriveRequestDto dto)
        {
            await ValidateAsync(dto, excludeId: null);
            var td = new TestDrive
            {
                CarId = dto.CarId,
                CustomerId = dto.CustomerId,
                EmployeeId = dto.EmployeeId,
                ScheduledAt = dto.ScheduledAt,
                Comment = dto.Comment,
                Status = TestDriveStatus.Planned
            };
            await _testDrives.AddAsync(td);
            return await GetByIdAsync(td.Id);
        }

        public async Task<TestDriveResponseDto> UpdateAsync(int id, TestDriveRequestDto dto)
        {
            var td = await _testDrives.GetByIdAsync(id) ?? throw new NotFoundException($"Тест-драйв #{id} не знайдено");
            if (td.Status != TestDriveStatus.Planned)
                throw new BusinessRuleException("Редагувати можна лише запланований тест-драйв");
            await ValidateAsync(dto, excludeId: id);

            td.CarId = dto.CarId;
            td.CustomerId = dto.CustomerId;
            td.EmployeeId = dto.EmployeeId;
            td.ScheduledAt = dto.ScheduledAt;
            td.Comment = dto.Comment;
            await _testDrives.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<TestDriveResponseDto> UpdateStatusAsync(int id, UpdateTestDriveStatusDto dto)
        {
            var td = await _testDrives.GetByIdAsync(id) ?? throw new NotFoundException($"Тест-драйв #{id} не знайдено");
            if (td.Status != TestDriveStatus.Planned)
                throw new BusinessRuleException("Статус можна змінити лише для запланованого тест-драйву");
            td.Status = dto.Status;
            if (dto.Comment != null) td.Comment = dto.Comment;
            await _testDrives.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var td = await _testDrives.GetByIdAsync(id) ?? throw new NotFoundException($"Тест-драйв #{id} не знайдено");
            await _testDrives.DeleteAsync(td);
        }

        // Менеджер з найменшою кількістю тест-драйвів, вільний у цей час
        public async Task<int> PickFreeEmployeeAsync(DateTime at)
        {
            var from = at - Slot;
            var to = at + Slot;
            var id = await _employees.Query()
                .Where(e => !e.TestDrives.Any(t => t.Status == TestDriveStatus.Planned && t.ScheduledAt > from && t.ScheduledAt < to))
                .OrderBy(e => e.TestDrives.Count(t => t.Status == TestDriveStatus.Planned))
                .Select(e => (int?)e.Id)
                .FirstOrDefaultAsync();
            return id ?? throw new BusinessRuleException("На цей час немає вільних менеджерів");
        }

        private async Task ValidateAsync(TestDriveRequestDto dto, int? excludeId)
        {
            if (dto.ScheduledAt <= DateTime.Now)
                throw new BusinessRuleException("Тест-драйв можна запланувати лише на майбутній час");

            var car = await _cars.GetByIdAsync(dto.CarId) ?? throw new NotFoundException($"Авто #{dto.CarId} не знайдено");
            if (car.Status == CarStatus.Sold)
                throw new BusinessRuleException("Неможливо записатися на тест-драйв проданого авто");
            if (!await _customers.ExistsAsync(dto.CustomerId))
                throw new NotFoundException($"Клієнта #{dto.CustomerId} не знайдено");
            if (!await _employees.ExistsAsync(dto.EmployeeId))
                throw new NotFoundException($"Працівника #{dto.EmployeeId} не знайдено");

            var from = dto.ScheduledAt - Slot;
            var to = dto.ScheduledAt + Slot;
            var busy = _testDrives.Query().Where(t => t.Id != excludeId && t.Status == TestDriveStatus.Planned
                                                     && t.ScheduledAt > from && t.ScheduledAt < to);

            if (await busy.AnyAsync(t => t.CarId == dto.CarId))
                throw new BusinessRuleException("Авто вже зайняте на цей час");
            if (await busy.AnyAsync(t => t.EmployeeId == dto.EmployeeId))
                throw new BusinessRuleException("Менеджер зайнятий на цей час");
        }
    }
}
