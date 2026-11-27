using api.DTO;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface ICustomerService
    {
        Task<List<CustomerResponseDto>> GetAllAsync(string? search);
        Task<CustomerResponseDto> GetByIdAsync(int id);
        Task<CustomerResponseDto> CreateAsync(CustomerRequestDto dto);
        Task<CustomerResponseDto> UpdateAsync(int id, CustomerRequestDto dto);
        Task DeleteAsync(int id);
    }

    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customers;

        public CustomerService(IRepository<Customer> customers) => _customers = customers;

        public async Task<List<CustomerResponseDto>> GetAllAsync(string? search)
        {
            var q = _customers.Query().Include(c => c.Sales).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                q = q.Where(c => c.FullName.Contains(s) || c.Phone.Contains(s) || (c.Email != null && c.Email.Contains(s)));
            }
            return (await q.OrderBy(c => c.FullName).ToListAsync()).Select(c => c.ToDto()).ToList();
        }

        public async Task<CustomerResponseDto> GetByIdAsync(int id) => (await LoadAsync(id)).ToDto();

        public async Task<CustomerResponseDto> CreateAsync(CustomerRequestDto dto)
        {
            var customer = new Customer();
            customer.Apply(dto);
            await _customers.AddAsync(customer);
            return customer.ToDto();
        }

        public async Task<CustomerResponseDto> UpdateAsync(int id, CustomerRequestDto dto)
        {
            var customer = await LoadAsync(id);
            customer.Apply(dto);
            await _customers.SaveChangesAsync();
            return customer.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await LoadAsync(id);
            if (customer.Sales.Count > 0)
                throw new BusinessRuleException("Неможливо видалити клієнта, що має покупки");
            await _customers.DeleteAsync(customer);
        }

        private async Task<Customer> LoadAsync(int id) =>
            await _customers.QueryTracked().Include(c => c.Sales).Include(c => c.TestDrives)
                .FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Клієнта #{id} не знайдено");
    }
}
