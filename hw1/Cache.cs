using System;
using System.Collections.Generic;

// Узагальнений кеш з обмеженням для класів (reference types)
public class Cache<T> where T : class
{
    private readonly int _capacity;
    private readonly Dictionary<string, T> _items;
    private readonly Queue<string> _order; // для відстеження черги елементів

    public Cache(int capacity)
    {
        _capacity = capacity;
        _items = new Dictionary<string, T>();
        _order = new Queue<string>();
    }

    // ➕ Додати елемент у кеш
    public void Add(string key, T value)
    {
        if (_items.ContainsKey(key))
        {
            _items[key] = value;
            return;
        }

        if (_items.Count >= _capacity)
        {
            // Видаляємо найстаріший елемент
            string oldestKey = _order.Dequeue();
            _items.Remove(oldestKey);
        }

        _items[key] = value;
        _order.Enqueue(key);
    }

    // 🔍 Отримати елемент із кешу
    public T? Get(string key)
    {
        if (_items.TryGetValue(key, out var value))
            return value;
        return null;
    }

    // 🧮 Алгоритм сортування (бульбашковий метод)
    public List<T> Sort(Comparison<T> comparison)
    {
        var list = new List<T>(_items.Values);
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (comparison(list[j], list[j + 1]) > 0)
                {
                    (list[j], list[j + 1]) = (list[j + 1], list[j]);
                }
            }
        }
        return list;
    }

    // 🖨️ Вивести всі елементи кешу
    public void ShowAll()
    {
        foreach (var pair in _items)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}
