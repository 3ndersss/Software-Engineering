using System;
using System.Collections.Generic;

public class Lab4_Arrays
{
    public static void Run()
    {
        // 1. Creating an array
        Console.WriteLine("=== Array Elements ===");

        int[] numbers = { 12, 25, 8, 40, 15 };

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"numbers[{i}] = {numbers[i]}");
        }

        // 2. Array statistics
        Console.WriteLine("\n=== Array Statistics ===");

        int sum = 0;
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];

            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        double average = (double)sum / numbers.Length;

        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Average: " + average);
        Console.WriteLine("Maximum: " + max);

        // 3. String array
        Console.WriteLine("\n=== String Array ===");

        string[] names = { "Anna", "Bohdan", "Andrii" };

        foreach (string name in names)
        {
            Console.WriteLine("Hello, " + name);
        }

        // 4. Working with List
        Console.WriteLine("\n=== List Operations ===");

        List<int> prices = new List<int>();

        prices.Add(10);
        prices.Add(20);
        prices.Add(35);
        prices.Add(5);
        prices.Add(50);

        Console.WriteLine("Original list: " +
                          string.Join(", ", prices));

        Console.WriteLine("Count: " + prices.Count);

        prices.Remove(5);

        Console.WriteLine("After removing 5: " +
                          string.Join(", ", prices));

        Console.WriteLine("New count: " + prices.Count);

        // 5. Searching
        Console.WriteLine("\n=== Search ===");

        if (prices.Contains(20))
        {
            Console.WriteLine("Value 20 found");
        }
        else
        {
            Console.WriteLine("Value not found");
        }

        // 6. Filtering
        Console.WriteLine("\n=== Filtering ===");

        List<int> results = new List<int>();

        foreach (int price in prices)
        {
            if (price > 10)
            {
                results.Add(price);
            }
        }

        Console.WriteLine("Values greater than 10: " +
                          string.Join(", ", results));

        // 7. Student grades
        Console.WriteLine("\n=== Student Grades ===");

        List<int> grades = new List<int>();

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Enter grade {i}: ");

            if (int.TryParse(Console.ReadLine(), out int grade)
                && grade >= 0 && grade <= 100)
            {
                grades.Add(grade);
            }
            else
            {
                Console.WriteLine("Invalid grade. Enter 0-100.");
                i--;
            }
        }

        int gradeSum = 0;

        foreach (int grade in grades)
        {
            gradeSum += grade;
        }

        double gradeAverage = (double)gradeSum / grades.Count;

        string result;

        if (gradeAverage >= 90)
            result = "Excellent";
        else if (gradeAverage >= 75)
            result = "Good";
        else if (gradeAverage >= 60)
            result = "Satisfactory";
        else
            result = "Failed";

        Console.WriteLine("Grades: " +
                          string.Join(", ", grades));

        Console.WriteLine(
            $"Average = {gradeAverage:F1} - Grade: {result}");
    }
}