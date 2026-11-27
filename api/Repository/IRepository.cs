namespace api.Repository
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();                 // без трекінгу, для читання
        IQueryable<T> QueryTracked();          // з трекінгом, для змін
        Task<T?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
    }
}
