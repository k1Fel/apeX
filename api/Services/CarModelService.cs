using api.DTO;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface ICarModelService
    {
        Task<List<CarModelResponseDto>> GetAllAsync(int? brandId);
        Task<CarModelResponseDto> GetByIdAsync(int id);
        Task<CarModelResponseDto> CreateAsync(CarModelRequestDto dto);
        Task<CarModelResponseDto> UpdateAsync(int id, CarModelRequestDto dto);
        Task DeleteAsync(int id);
    }

    public class CarModelService : ICarModelService
    {
        private readonly IRepository<CarModel> _models;
        private readonly IRepository<Brand> _brands;
        private readonly IRepository<Car> _cars;

        public CarModelService(IRepository<CarModel> models, IRepository<Brand> brands, IRepository<Car> cars)
        {
            _models = models;
            _brands = brands;
            _cars = cars;
        }

        public async Task<List<CarModelResponseDto>> GetAllAsync(int? brandId)
        {
            var q = _models.Query().Include(m => m.Brand).AsQueryable();
            if (brandId.HasValue) q = q.Where(m => m.BrandId == brandId);
            return (await q.OrderBy(m => m.Brand!.Name).ThenBy(m => m.Name).ToListAsync())
                .Select(m => m.ToDto()).ToList();
        }

        public async Task<CarModelResponseDto> GetByIdAsync(int id) => (await LoadAsync(id)).ToDto();

        public async Task<CarModelResponseDto> CreateAsync(CarModelRequestDto dto)
        {
            await EnsureBrandAsync(dto.BrandId);
            var model = new CarModel();
            model.Apply(dto);
            await _models.AddAsync(model);
            return await GetByIdAsync(model.Id);
        }

        public async Task<CarModelResponseDto> UpdateAsync(int id, CarModelRequestDto dto)
        {
            await EnsureBrandAsync(dto.BrandId);
            var model = await LoadAsync(id);
            model.Apply(dto);
            await _models.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var model = await LoadAsync(id);
            if (await _cars.Query().AnyAsync(c => c.CarModelId == id))
                throw new BusinessRuleException("Неможливо видалити модель, до якої прив'язані авто");
            await _models.DeleteAsync(model);
        }

        private async Task EnsureBrandAsync(int brandId)
        {
            if (!await _brands.ExistsAsync(brandId))
                throw new NotFoundException($"Марку #{brandId} не знайдено");
        }

        private async Task<CarModel> LoadAsync(int id) =>
            await _models.QueryTracked().Include(m => m.Brand).FirstOrDefaultAsync(m => m.Id == id)
            ?? throw new NotFoundException($"Модель #{id} не знайдено");
    }
}
