using System;

public class DataTypes
{
    public static void Run()
    {
        int health = 100;
        float speed = 4.5f;
        string playerName = "Hero";
        bool isAlive = true;

        Console.WriteLine("=== Player Statistics ===");
        Console.WriteLine("Player name: " + playerName);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Speed: " + speed);
        Console.WriteLine("Is alive: " + isAlive);

        int a = 20;
        int b = 5;

        Console.WriteLine("\n=== Arithmetic Operations ===");
        Console.WriteLine("Sum: " + (a + b));
        Console.WriteLine("Difference: " + (a - b));
        Console.WriteLine("Product: " + (a * b));
        Console.WriteLine("Division: " + (a / b));
        Console.WriteLine("Remainder: " + (a % b));

        Console.WriteLine("\n=== Logical Operations ===");
        Console.WriteLine("Health > 0: " + (health > 0));
        Console.WriteLine("Can move: " + (health > 0 && isAlive));

        string message = "Player " + playerName + " is ready!";
        Console.WriteLine(message);
    }
}