
using System;
using System.Collections.Generic;

namespace BankingSystem;

public interface IRepository<T>
{
    void Add(T item);
    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Func<T, bool> predicate);
    bool Remove(Func<T, bool> predicate);
}
