using System;




Console.WriteLine("=== TICKET PRICE CALCULATOR ===");

Console.Write("Enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());

Console.Write("Are you a student? (yes/no): ");
string student = Console.ReadLine()?.ToLower();

double basePrice = 1000;
double discount = 0;

if (age < 12)
    discount = 0.50;
else if (student == "yes" && age >= 12 && age < 25)
    discount = 0.25;
else if (age >= 60)
    discount = 0.40;
else
    discount = 0.0;

double finalPrice = basePrice - (basePrice * discount);

Console.WriteLine($"\nBase Ticket Price: {basePrice} PKR");
Console.WriteLine($"Discount Applied: {discount * 100}%");
Console.WriteLine($"Final Price: {finalPrice} PKR");
