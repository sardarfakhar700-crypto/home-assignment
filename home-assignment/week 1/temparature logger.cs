using System;



int N;

while (true)
{
    Console.Write("Enter the number of temperature readings (N > 0): ");
    if (int.TryParse(Console.ReadLine(), out N) && N > 0)
    {
        break;
    }
    Console.WriteLine("Invalid input. Please enter an integer greater than 0.");
}

int[] temps = new int[N];

for (int i = 0; i < N; i++)
{
    while (true)
    {
        Console.Write($"Enter temperature #{i + 1}: ");
        if (int.TryParse(Console.ReadLine(), out temps[i]))
        {
            break;
        }
        Console.WriteLine("Invalid input. Please enter an integer value.");
    }
}

int min = temps[0];
int max = temps[0];
int sum = 0;

for (int i = 0; i < N; i++)
{
    if (temps[i] < min) min = temps[i];
    if (temps[i] > max) max = temps[i];
    sum += temps[i];
}

double avg = (double)sum / N;

Console.WriteLine("\n--- Temperature Statistics ---");
Console.WriteLine($"Minimum Temperature: {min}");
Console.WriteLine($"Maximum Temperature: {max}");
Console.WriteLine($"Average Temperature: {avg:F2}");


