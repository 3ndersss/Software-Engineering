using System;

public class IndependentTasks
{
    // Task 1. Prime number check
    public static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i <= number / i; i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    // Task 2. Maximum array element
    public static int FindMax(int[] numbers)
    {
        int max = numbers[0];

        foreach (int number in numbers)
        {
            if (number > max)
                max = number;
        }

        return max;
    }

    // Task 3. Counting vowels
    public static int CountVowels(string text)
    {
        string vowels = "aeiouаеєиіїоуюя";
        int count = 0;

        foreach (char letter in text.ToLowerInvariant())
        {
            if (vowels.Contains(letter))
                count++;
        }

        return count;
    }

    // Task 4. Multiplication table
    public static void MultiplicationTable(int number)
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(
                $"{number} x {i} = {number * i}");
        }
    }

    // Demonstration of independent tasks
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: Prime Numbers ===");

        int[] testNumbers = { 7, 12, 17, 25 };

        foreach (int number in testNumbers)
        {
            Console.WriteLine(
                $"{number} is prime: {IsPrime(number)}");
        }

        Console.WriteLine("\n=== Task 2: Maximum Value ===");

        int[] numbers = { 15, 42, 8, 67, 23 };

        Console.WriteLine("Array: " +
                          string.Join(", ", numbers));

        Console.WriteLine("Maximum: " + FindMax(numbers));

        Console.WriteLine("\n=== Task 3: Counting Vowels ===");

        string text = "Software Engineering";

        Console.WriteLine("Text: " + text);
        Console.WriteLine("Vowels: " + CountVowels(text));

        Console.WriteLine("\n=== Task 4: Multiplication Table ===");

        MultiplicationTable(7);
    }
}