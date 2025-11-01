namespace DalApi;

using System;
using System.Collections.Generic;

public interface ICrud<T>
{
    int Create(T item);
    T? Read(int id);
    IEnumerable<T> ReadAll(Func<T, bool>? predicate = null);
    void Update(T item);
    void Delete(int id);
    void DeleteAll();
}
