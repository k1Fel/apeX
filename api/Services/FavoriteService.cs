using api.DTO;
using api.Exceptions;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;

namespace api.Services
{
    public interface IFavoriteService
    {
        Task<List<CarResponseDto>> GetAsync(int accountId);
        Task AddAsync(int accountId, int carId);
        Task RemoveAsync(int accountId, int carId);
    }

    public class FavoriteService : IFavoriteService
    {
        private readonly IRepository<Favorite> _favorites;
        private readonly IRepository<Car> _cars;

        public FavoriteService(IRepository<Favorite> favorites, IRepository<Car> cars)
        {
            _favorites = favorites;
            _cars = cars;
        }

        public async Task<List<CarResponseDto>> GetAsync(int accountId)
        {
            var carIds = _favorites.Query().Where(f => f.AccountId == accountId).Select(f => f.CarId);
            return (await _cars.Query().WithDetails().Where(c => carIds.Contains(c.Id)).ToListAsync())
                .Select(c => c.ToDto()).ToList();
        }

        public async Task AddAsync(int accountId, int carId)
        {
            if (!await _cars.ExistsAsync(carId))
                throw new NotFoundException($"Авто #{carId} не знайдено");
            if (await _favorites.Query().AnyAsync(f => f.AccountId == accountId && f.CarId == carId))
                return; // ідемпотентно
            await _favorites.AddAsync(new Favorite { AccountId = accountId, CarId = carId });
        }

        public async Task RemoveAsync(int accountId, int carId)
        {
            var fav = await _favorites.QueryTracked().FirstOrDefaultAsync(f => f.AccountId == accountId && f.CarId == carId)
                ?? throw new NotFoundException("Авто немає в обраному");
            await _favorites.DeleteAsync(fav);
        }
    }
}
