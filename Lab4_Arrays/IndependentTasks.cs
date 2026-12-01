using System;
using System.Collections.Generic;

public class IndependentTasks
{
    public static void Run()
    {
        // Task 1. Minimum array element
        Console.WriteLine("\n=== Task 1: Minimum Value ===");

        int[] numbers = { 18, 7, 32, 4, 25, 16 };
        int min = numbers[0];

        foreach (int number in numbers)
        {
            if (number < min)
            {
                min = number;
            }
        }

        Console.WriteLine("Array: " +
                          string.Join(", ", numbers));
        Console.WriteLine("Minimum: " + min);

        // Task 2. Random numbers and sorting
        Console.WriteLine("\n=== Task 2: Sorting ===");

        Random random = new Random();
        List<int> randomNumbers = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            randomNumbers.Add(random.Next(1, 101));
        }

        Console.WriteLine("Before sorting: " +
                          string.Join(", ", randomNumbers));

        randomNumbers.Sort();

        Console.WriteLine("After sorting: " +
                          string.Join(", ", randomNumbers));

        // Task 3. Sum of even numbers
        Console.WriteLine("\n=== Task 3: Sum of Even Numbers ===");

        int sum = 0;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        Console.WriteLine("Sum of even numbers: " + sum);

        // Task 4. Combining two lists
        Console.WriteLine("\n=== Task 4: Combining Lists ===");

        List<int> firstList = new List<int> { 10, 20, 30 };
        List<int> secondList = new List<int> { 40, 50, 60 };

        Console.WriteLine("First list: " +
                          string.Join(", ", firstList));

        Console.WriteLine("Second list: " +
                          string.Join(", ", secondList));

        List<int> combined = new List<int>(firstList);
        combined.AddRange(secondList);

        Console.WriteLine("Combined list: " +
                          string.Join(", ", combined));

        Console.WriteLine("Total elements: " + combined.Count);
    }
}