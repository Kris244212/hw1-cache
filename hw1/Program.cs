using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Створення кешу з місткістю 3
        Cache<User> cache = new Cache<User>(3);

        cache.Add("1", new User("Іван", 25));
        cache.Add("2", new User("Марія", 19));
        cache.Add("3", new User("Олег", 30));

        // Додаємо четвертого — найстаріший видаляється
        cache.Add("4", new User("Світлана", 27));

        Console.WriteLine("📦 Кеш після додавання елементів:");
        cache.ShowAll();

        Console.WriteLine("\n📊 Відсортований список за віком:");
        var sorted = cache.Sort((a, b) => a.Age.CompareTo(b.Age));
        foreach (var user in sorted)
        {
            Console.WriteLine(user);
        }
    }
}

// 👤 Клас користувача
public class User
{
    public string Name { get; set; } = string.Empty; // початкове значення, щоб не було warning
    public int Age { get; set; }

    public User() { }

    public User(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name}, {Age} років";
    }
}


