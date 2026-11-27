using api.DTO;
using api.Enums;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface ICarService
    {
        Task<PagedResult<CarResponseDto>> SearchAsync(CarFilterDto filter);
        Task<CarResponseDto> GetByIdAsync(int id);
        Task<CarResponseDto> CreateAsync(CarRequestDto dto);
        Task<CarResponseDto> UpdateAsync(int id, CarRequestDto dto);
        Task DeleteAsync(int id);
    }

    public class CarService : ICarService
    {
        private readonly IRepository<Car> _cars;
        private readonly IRepository<CarModel> _models;

        public CarService(IRepository<Car> cars, IRepository<CarModel> models)
        {
            _cars = cars;
            _models = models;
        }

        public async Task<PagedResult<CarResponseDto>> SearchAsync(CarFilterDto f)
        {
            var q = _cars.Query().WithDetails();

            if (f.BrandId.HasValue) q = q.Where(c => c.CarModel!.BrandId == f.BrandId);
            if (f.CarModelId.HasValue) q = q.Where(c => c.CarModelId == f.CarModelId);
            if (f.BodyType.HasValue) q = q.Where(c => c.CarModel!.BodyType == f.BodyType);
            if (f.EngineType.HasValue) q = q.Where(c => c.EngineType == f.EngineType);
            if (f.Transmission.HasValue) q = q.Where(c => c.Transmission == f.Transmission);
            if (f.Status.HasValue) q = q.Where(c => c.Status == f.Status);
            if (f.PriceFrom.HasValue) q = q.Where(c => c.Price >= f.PriceFrom);
            if (f.PriceTo.HasValue) q = q.Where(c => c.Price <= f.PriceTo);
            if (f.YearFrom.HasValue) q = q.Where(c => c.Year >= f.YearFrom);
            if (f.YearTo.HasValue) q = q.Where(c => c.Year <= f.YearTo);
            if (f.MaxMileage.HasValue) q = q.Where(c => c.Mileage <= f.MaxMileage);
            if (!string.IsNullOrWhiteSpace(f.Search))
            {
                var s = f.Search.Trim();
                q = q.Where(c => c.CarModel!.Brand!.Name.Contains(s) || c.CarModel.Name.Contains(s)
                              || c.Vin.Contains(s) || c.Color.Contains(s));
            }

            q = (f.SortBy.ToLowerInvariant(), f.Desc) switch
            {
                ("price", false) => q.OrderBy(c => c.Price),
                ("price", true) => q.OrderByDescending(c => c.Price),
                ("year", false) => q.OrderBy(c => c.Year),
                ("year", true) => q.OrderByDescending(c => c.Year),
                ("mileage", false) => q.OrderBy(c => c.Mileage),
                ("mileage", true) => q.OrderByDescending(c => c.Mileage),
                (_, false) => q.OrderBy(c => c.ArrivalDate),
                _ => q.OrderByDescending(c => c.ArrivalDate)
            };

            var total = await q.CountAsync();
            var items = await q.Skip((f.Page - 1) * f.PageSize).Take(f.PageSize).ToListAsync();
            return new PagedResult<CarResponseDto>(items.Select(c => c.ToDto()).ToList(), total, f.Page, f.PageSize);
        }

        public async Task<CarResponseDto> GetByIdAsync(int id) => (await LoadAsync(id, tracked: false)).ToDto();

        public async Task<CarResponseDto> CreateAsync(CarRequestDto dto)
        {
            await ValidateAsync(dto);
            if (dto.Status == CarStatus.Sold)
                throw new BusinessRuleException("Статус Sold встановлюється лише через оформлення продажу");

            var car = new Car();
            car.Apply(dto);
            await _cars.AddAsync(car);
            return await GetByIdAsync(car.Id);
        }

        public async Task<CarResponseDto> UpdateAsync(int id, CarRequestDto dto)
        {
            await ValidateAsync(dto);
            var car = await LoadAsync(id, tracked: true);

            var isSold = car.Status == CarStatus.Sold;
            if (isSold != (dto.Status == CarStatus.Sold))
                throw new BusinessRuleException("Статус Sold змінюється лише через продажі");

            car.Apply(dto);
            await _cars.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var car = await LoadAsync(id, tracked: true);
            if (car.Status == CarStatus.Sold)
                throw new BusinessRuleException("Неможливо видалити продане авто");
            await _cars.DeleteAsync(car);
        }

        private async Task ValidateAsync(CarRequestDto dto)
        {
            if (!await _models.ExistsAsync(dto.CarModelId))
                throw new NotFoundException($"Модель #{dto.CarModelId} не знайдено");
            if (dto.EngineType != EngineType.Electric && dto.EngineVolume is null)
                throw new BusinessRuleException("Для ДВЗ та гібридів потрібно вказати об'єм двигуна");
        }

        private async Task<Car> LoadAsync(int id, bool tracked)
        {
            var q = tracked ? _cars.QueryTracked() : _cars.Query();
            return await q.WithDetails().FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new NotFoundException($"Авто #{id} не знайдено");
        }
    }
}
