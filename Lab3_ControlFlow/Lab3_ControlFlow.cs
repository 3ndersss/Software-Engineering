using System;

public class Lab3_ControlFlow
{
    public static void Run()
    {
        // 1. Simple if statement
        Console.WriteLine("=== IF Statement ===");

        int score = 15;

        if (score > 10)
        {
            Console.WriteLine("You win!");
        }

        // 2. IF-ELSE statement
        Console.WriteLine("\n=== IF-ELSE Statement ===");

        int[] scores = { 15, 10, 5 };

        foreach (int value in scores)
        {
            if (value > 10)
                Console.WriteLine($"Score {value}: You win!");
            else
                Console.WriteLine($"Score {value}: Try again!");
        }

        // 3. Switch-case
        Console.WriteLine("\n=== Switch Statement ===");

        int level = 2;

        switch (level)
        {
            case 1:
                Console.WriteLine("Easy");
                break;
            case 2:
                Console.WriteLine("Medium");
                break;
            case 3:
                Console.WriteLine("Hard");
                break;
            default:
                Console.WriteLine("Invalid level");
                break;
        }

        // 4. FOR loop
        Console.WriteLine("\n=== FOR Loop ===");

        for (int i = 1; i <= 5; i++)
        {
            Console.Write(i + " ");
        }

        // 5. WHILE loop
        Console.WriteLine("\n\n=== WHILE Loop ===");

        int count = 5;

        while (count >= 1)
        {
            Console.Write(count + " ");
            count--;
        }

        // 6. DO-WHILE loop
        Console.WriteLine("\n\n=== DO-WHILE Loop ===");

        int number;

        do
        {
            Console.Write("Enter a number (0 to exit): ");

            if (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Invalid input.");
                number = -1;
            }
            else
            {
                Console.WriteLine("Entered: " + number);
            }

        } while (number != 0);

        // 7. Sum of even numbers
        Console.WriteLine("\n=== Sum of Even Numbers ===");

        int sum = 0;

        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
        }

        Console.WriteLine("Sum of even numbers: " + sum);
    }
}