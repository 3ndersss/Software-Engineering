using System;

public class IndependentTasks
{
    public static void Run()
    {
        // Task 1. Even or odd number
        Console.WriteLine("\n=== Task 1: Even or Odd ===");
        Console.Write("Enter an integer: ");

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if (number % 2 == 0)
                Console.WriteLine("Even number");
            else
                Console.WriteLine("Odd number");
        }
        else
        {
            Console.WriteLine("Invalid input");
        }

        // Task 2. Sum from 1 to N
        Console.WriteLine("\n=== Task 2: Sum from 1 to N ===");
        Console.Write("Enter N: ");

        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            long sum = 0;

            for (long i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine("Sum: " + sum);
        }
        else
        {
            Console.WriteLine("Invalid input");
        }

        // Task 3. Season by month
        Console.WriteLine("\n=== Task 3: Seasons ===");
        Console.Write("Enter month number (1-12): ");

        int.TryParse(Console.ReadLine(), out int month);

        switch (month)
        {
            case 12:
            case 1:
            case 2:
                Console.WriteLine("Winter");
                break;

            case 3:
            case 4:
            case 5:
                Console.WriteLine("Spring");
                break;

            case 6:
            case 7:
            case 8:
                Console.WriteLine("Summer");
                break;

            case 9:
            case 10:
            case 11:
                Console.WriteLine("Autumn");
                break;

            default:
                Console.WriteLine("Invalid month");
                break;
        }

        // Task 4. Multiplication table
        Console.WriteLine("\n=== Task 4: Multiplication Table ===");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"5 x {i} = {5 * i}");
        }
    }
}