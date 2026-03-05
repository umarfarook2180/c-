
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingSystem;

public class Repository<T> : IRepository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        _items.Add(item);
    }

    public IEnumerable<T> GetAll() => _items.ToList();

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        return _items.Where(predicate);
    }

    public bool Remove(Func<T, bool> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        var matches = _items.Where(predicate).ToList();
        foreach (var m in matches)
            _items.Remove(m);
        return matches.Count > 0;
    }
}
