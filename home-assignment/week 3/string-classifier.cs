using System;


Console.WriteLine("=== STRING CLASSIFIER ===");

Console.Write("Enter a string: ");
string input = Console.ReadLine();

if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Empty");
}
else if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Whitespace");
}
else if (input.Length < 5)
{
    Console.WriteLine("Short");
}
else if (input.Length <= 10)
{
    Console.WriteLine("Medium");
}
else
{
    Console.WriteLine("Long");
}
