using System;

class UnitConverterPro
{
    static void Main()
    {
        int? lastChoice = null;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Unit Converter Pro ---");
            Console.WriteLine("1. Kilometers to Miles");
            Console.WriteLine("2. Kilograms to Pounds");
            Console.WriteLine("3. Celsius to Fahrenheit");
            Console.WriteLine("4. Meters to Feet");
            Console.WriteLine("0. Exit");

            if (lastChoice != null)
            {
                Console.WriteLine($"[Enter] to repeat last choice ({lastChoice})");
            }

            Console.Write("Select an option: ");
            string input = Console.ReadLine();

            int choice;
            if (string.IsNullOrWhiteSpace(input) && lastChoice != null)
            {
                choice = lastChoice.Value;
                Console.WriteLine($"Repeating last choice ({choice})...");
            }
            else if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ConvertKmToMiles();
                    lastChoice = 1;
                    break;
                case 2:
                    ConvertKgToPounds();
                    lastChoice = 2;
                    break;
                case 3:
                    ConvertCelsiusToFahrenheit();
                    lastChoice = 3;
                    break;
                case 4:
                    ConvertMetersToFeet();
                    lastChoice = 4;
                    break;
                case 0:
                    running = false;
                    Console.WriteLine("Exiting program... Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Please select a valid option.");
                    break;
            }
        }
    }

    static void ConvertKmToMiles()
    {
        double km = ReadDouble("Enter kilometers: ");
        double miles = km * 0.621371;
        Console.WriteLine($"{km:F2} km = {miles:F2} miles");
    }

    static void ConvertKgToPounds()
    {
        double kg = ReadDouble("Enter kilograms: ");
        double pounds = kg * 2.20462;
        Console.WriteLine($"{kg:F2} kg = {pounds:F2} lb");
    }

    static void ConvertCelsiusToFahrenheit()
    {
        double celsius = ReadDouble("Enter Celsius: ");
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius:F2} °C = {fahrenheit:F2} °F");
    }

    static void ConvertMetersToFeet()
    {
        double meters = ReadDouble("Enter meters: ");
        double feet = meters * 3.28084;
        Console.WriteLine($"{meters:F2} m = {feet:F2} ft");
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out double value))
            {
                return value;
            }
            Console.WriteLine("Invalid number! Please try again.");
        }
    }
}
