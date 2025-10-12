using System;




Console.WriteLine("=== MENU DISPATCHER ===");
Console.WriteLine("1. Say Hello");
Console.WriteLine("2. Show Current Date");
Console.WriteLine("3. Calculate Square of a Number");
Console.WriteLine("4. Display Random Number");
Console.WriteLine("5. Exit");

Console.Write("\nEnter your choice (1-5): ");
int choice = Convert.ToInt32(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.WriteLine("Hello! Hope you're having a great day!");
        break;

    case 2:
        Console.WriteLine($"Current Date and Time: {DateTime.Now}");
        break;

    case 3:
        Console.Write("Enter a number: ");
        double num = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Square: {num * num}");
        break;

    case 4:
        Random rand = new Random();
        Console.WriteLine($"Random number: {rand.Next(1, 101)}");
        break;

    case 5:
        Console.WriteLine("Exiting... Goodbye!");
        break;

    default:
        Console.WriteLine("Invalid choice! Please select a number between 1 and 5.");
        break;
}
