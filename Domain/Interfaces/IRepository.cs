namespace Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity, CancellationToken token);
        Task<int> DeleteAsync(T entity, CancellationToken token);
        Task<int> DeleteByIdAsync(Guid id, CancellationToken token);
        Task<int> UpdateAsync(T entity, CancellationToken token);
        Task<List<T>> GetAllAsync(CancellationToken token);
        Task<T> GetByIdAsync(Guid id, CancellationToken token);
    }
}
