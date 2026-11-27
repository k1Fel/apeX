using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    // Набори Include, що повторюються в сервісах
    public static class QueryExtensions
    {
        public static IQueryable<Car> WithDetails(this IQueryable<Car> q) =>
            q.Include(c => c.CarModel!).ThenInclude(m => m.Brand);

        public static IQueryable<Sale> WithDetails(this IQueryable<Sale> q) =>
            q.Include(s => s.Car!).ThenInclude(c => c.CarModel!).ThenInclude(m => m.Brand)
             .Include(s => s.Customer)
             .Include(s => s.Employee);

        public static IQueryable<TestDrive> WithDetails(this IQueryable<TestDrive> q) =>
            q.Include(t => t.Car!).ThenInclude(c => c.CarModel!).ThenInclude(m => m.Brand)
             .Include(t => t.Customer)
             .Include(t => t.Employee);
    }
}
