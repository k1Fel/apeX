using api.Data;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _set;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public IQueryable<T> Query() => _set.AsNoTracking();
        public IQueryable<T> QueryTracked() => _set;

        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public async Task<bool> ExistsAsync(int id) => await _set.FindAsync(id) != null;

        public async Task<T> AddAsync(T entity)
        {
            _set.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _set.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _set.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
