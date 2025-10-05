using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid input: Name cannot be empty.");
            return;
        }

        Console.Write("Enter your city: ");
        string city = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Invalid input: City cannot be empty.");
            return;
        }

        Console.Write("Enter your age: ");
        string ageText = Console.ReadLine()?.Trim();
        bool isValidAge = int.TryParse(ageText, out int age);

        if (!isValidAge || age <= 0 || age > 120)
        {
            Console.WriteLine("Invalid input: Age must be a valid number between 1 and 120.");
            return;
        }

        Console.WriteLine("\n--- Profile Summary ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"City: {city}");
    }
}
