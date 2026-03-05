
namespace TaskManagementSystem.Core;

/// <summary>
/// Generic repository abstraction for async access.
/// </summary>
public interface IRepository<T> where T : class
{
    Task AddAsync(T item);
    Task<List<T>> GetAllAsync();
    Task<T?> FindByIdAsync(int id);
}
