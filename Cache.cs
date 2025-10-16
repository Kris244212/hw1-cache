using System;
using System.Collections.Generic;

public class Cache<T> where T : class, new()
{
    private readonly int capacity;
    private readonly Dictionary<string, (T Item, DateTime AddedAt)> cache;

    public Cache(int capacity)
    {
        this.capacity = capacity;
        cache = new Dictionary<string, (T, DateTime)>();
    }

    public void Add(string key, T item)
    {
        if (cache.Count >= capacity)
        {
            RemoveOldest();
        }
        cache[key] = (item, DateTime.Now);
    }

    public T Get(string key)
    {
        return cache.ContainsKey(key) ? cache[key].Item : null;
    }

    private void RemoveOldest()
    {
        string oldestKey = null;
        DateTime oldestTime = DateTime.MaxValue;

        foreach (var entry in cache)
        {
            if (entry.Value.AddedAt < oldestTime)
            {
                oldestTime = entry.Value.AddedAt;
                oldestKey = entry.Key;
            }
        }

        if (oldestKey != null)
            cache.Remove(oldestKey);
    }

    public List<T> Sort(Func<T, T, int> compare)
    {
        List<T> list = new List<T>();
        foreach (var kv in cache)
            list.Add(kv.Value.Item);

        // Сортування бульбашкою
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (compare(list[j], list[j + 1]) > 0)
                {
                    var temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }

        return list;
    }
}
