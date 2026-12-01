using System;

public class Lab5_Methods
{
    // Method without parameters
    public static void Hello()
    {
        Console.WriteLine("Hello, World!");
    }

    // Method with a parameter
    public static void GreetUser(string name)
    {
        Console.WriteLine("Hello, " + name + "!");
    }

    // Method returning a value
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    // Method with an out parameter
    public static void Square(int value, out int result)
    {
        result = value * value;
    }

    // Method with a ref parameter
    public static void Increase(ref int value)
    {
        value += 10;
    }

    // Sum of even array elements
    public static int SumEven(int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                sum += n;
            }
        }

        return sum;
    }

    // Minimum of three numbers
    public static int Minimum(int a, int b, int c)
    {
        return Math.Min(a, Math.Min(b, c));
    }

    // Maximum of three numbers
    public static int Maximum(int a, int b, int c)
    {
        return Math.Max(a, Math.Max(b, c));
    }

    // Arithmetic mean
    public static double Average(int a, int b, int c)
    {
        return ((double)a + b + c) / 3;
    }

    // Main demonstration
    public static void Run()
    {
        Console.WriteLine("=== Method Without Parameters ===");
        Hello();

        Console.WriteLine("\n=== Method With Parameters ===");
        GreetUser("Andrii");
        GreetUser("Bohdan");
        GreetUser("Anna");

        Console.WriteLine("\n=== Returning a Value ===");

        int product = Multiply(7, 6);
        Console.WriteLine("7 * 6 = " + product);

        Console.WriteLine("\n=== OUT Parameter ===");

        Square(8, out int squared);
        Console.WriteLine("Square of 8: " + squared);

        Console.WriteLine("\n=== REF Parameter ===");

        int value = 20;

        Console.WriteLine("Before: " + value);
        Increase(ref value);
        Console.WriteLine("After: " + value);

        Console.WriteLine("\n=== Sum of Even Numbers ===");

        int[] numbers = { 4, 7, 12, 15, 20, 3 };

        Console.WriteLine("Array: " +
                          string.Join(", ", numbers));

        Console.WriteLine("Sum: " + SumEven(numbers));

        Console.WriteLine("\n=== Additional Task ===");

        int a = 12;
        int b = 30;
        int c = 18;

        Console.WriteLine($"Numbers: {a}, {b}, {c}");
        Console.WriteLine("Minimum: " + Minimum(a, b, c));
        Console.WriteLine("Maximum: " + Maximum(a, b, c));
        Console.WriteLine("Average: " + Average(a, b, c));
    }
}