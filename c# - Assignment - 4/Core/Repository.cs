
using System.Reflection;

namespace TaskManagementSystem.Core;

/// <summary>
/// Simple in-memory repository implementation to keep the assignment focused
/// on async patterns and layering. Thread-safe using a semaphore.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items = new();
    private readonly SemaphoreSlim _gate = new(1,1);

    public async Task AddAsync(T item)
    {
        await _gate.WaitAsync();
        try
        {
            _items.Add(item);
        }
        finally
        {
            _gate.Release();
        }
        await Task.CompletedTask;
    }

    public async Task<List<T>> GetAllAsync()
    {
        await _gate.WaitAsync();
        try
        {
            return _items.ToList();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<T?> FindByIdAsync(int id)
    {
        await _gate.WaitAsync();
        try
        {
            // Try to find a property named "Id" of type int
            var prop = typeof(T).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return null;
            return _items.FirstOrDefault(x => prop.GetValue(x) is int v && v == id);
        }
        finally
        {
            _gate.Release();
        }
    }
}
