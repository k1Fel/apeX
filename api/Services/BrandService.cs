using api.DTO;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface IBrandService
    {
        Task<List<BrandResponseDto>> GetAllAsync();
        Task<BrandResponseDto> GetByIdAsync(int id);
        Task<BrandResponseDto> CreateAsync(BrandRequestDto dto);
        Task<BrandResponseDto> UpdateAsync(int id, BrandRequestDto dto);
        Task DeleteAsync(int id);
    }

    public class BrandService : IBrandService
    {
        private readonly IRepository<Brand> _brands;

        public BrandService(IRepository<Brand> brands) => _brands = brands;

        public async Task<List<BrandResponseDto>> GetAllAsync() =>
            (await _brands.Query().Include(b => b.Models).OrderBy(b => b.Name).ToListAsync())
                .Select(b => b.ToDto()).ToList();

        public async Task<BrandResponseDto> GetByIdAsync(int id) => (await LoadAsync(id)).ToDto();

        public async Task<BrandResponseDto> CreateAsync(BrandRequestDto dto)
        {
            var brand = new Brand();
            brand.Apply(dto);
            await _brands.AddAsync(brand);
            return brand.ToDto();
        }

        public async Task<BrandResponseDto> UpdateAsync(int id, BrandRequestDto dto)
        {
            var brand = await LoadAsync(id);
            brand.Apply(dto);
            await _brands.SaveChangesAsync();
            return brand.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var brand = await LoadAsync(id);
            if (brand.Models.Count > 0)
                throw new BusinessRuleException("Неможливо видалити марку, що має моделі");
            await _brands.DeleteAsync(brand);
        }

        private async Task<Brand> LoadAsync(int id) =>
            await _brands.QueryTracked().Include(b => b.Models).FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new NotFoundException($"Марку #{id} не знайдено");
    }
}
