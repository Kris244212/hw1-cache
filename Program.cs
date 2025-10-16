using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Cache<User> cache = new Cache<User>(3);

        cache.Add("1", new User("Іван", 25));
        cache.Add("2", new User("Марія", 19));
        cache.Add("3", new User("Олег", 30));
        cache.Add("4", new User("Світлана", 27)); // Найстаріший елемент видалиться

        Console.WriteLine("Кеш після додавання елементів:");
        foreach (var u in cache.Sort((a, b) => a.Age.CompareTo(b.Age)))
        {
            Console.WriteLine(u);
        }
    }
}

public class User
{
    public string Name { get; set; }
    public int Age { get; set; }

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

