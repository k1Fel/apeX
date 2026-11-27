using api.DTO;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDto>> GetAllAsync();
        Task<EmployeeResponseDto> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(EmployeeRequestDto dto);
        Task<EmployeeResponseDto> UpdateAsync(int id, EmployeeRequestDto dto);
        Task DeleteAsync(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IRepository<Employee> _employees;
        private readonly IRepository<Account> _accounts;

        public EmployeeService(IRepository<Employee> employees, IRepository<Account> accounts)
        {
            _employees = employees;
            _accounts = accounts;
        }

        public async Task<List<EmployeeResponseDto>> GetAllAsync() =>
            (await _employees.Query().OrderBy(e => e.FullName).ToListAsync()).Select(e => e.ToDto()).ToList();

        public async Task<EmployeeResponseDto> GetByIdAsync(int id) => (await LoadAsync(id)).ToDto();

        public async Task<EmployeeResponseDto> CreateAsync(EmployeeRequestDto dto)
        {
            await EnsureAccountAsync(dto.AccountId);
            var employee = new Employee();
            employee.Apply(dto);
            await _employees.AddAsync(employee);
            return employee.ToDto();
        }

        public async Task<EmployeeResponseDto> UpdateAsync(int id, EmployeeRequestDto dto)
        {
            await EnsureAccountAsync(dto.AccountId);
            var employee = await LoadAsync(id);
            employee.Apply(dto);
            await _employees.SaveChangesAsync();
            return employee.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _employees.QueryTracked().Include(e => e.Sales).Include(e => e.TestDrives)
                .FirstOrDefaultAsync(e => e.Id == id)
                ?? throw new NotFoundException($"Працівника #{id} не знайдено");
            if (employee.Sales.Count > 0 || employee.TestDrives.Count > 0)
                throw new BusinessRuleException("Неможливо видалити працівника, що має продажі або тест-драйви");
            await _employees.DeleteAsync(employee);
        }

        private async Task EnsureAccountAsync(int? accountId)
        {
            if (accountId.HasValue && !await _accounts.ExistsAsync(accountId.Value))
                throw new NotFoundException($"Акаунт #{accountId} не знайдено");
        }

        private async Task<Employee> LoadAsync(int id) =>
            await _employees.GetByIdAsync(id) ?? throw new NotFoundException($"Працівника #{id} не знайдено");
    }
}
