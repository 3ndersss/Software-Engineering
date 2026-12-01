using System;

public class EnemyStats
{
    public static void Run()
    {
        string enemyName = "Orc";
        int attackPower = 30;
        int health = 120;
        float speed = 3.5f;
        int playerArmor = 5;
        int playerHealth = 100;

        int damage = attackPower - playerArmor;
        playerHealth = playerHealth - damage;

        Console.WriteLine("\n=== Enemy Statistics ===");
        Console.WriteLine("Enemy name: " + enemyName);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Attack power: " + attackPower);
        Console.WriteLine("Movement speed: " + speed);
        Console.WriteLine("Is alive: " + (health > 0));

        Console.WriteLine("\n=== Combat Simulation ===");
        Console.WriteLine("Enemy " + enemyName +
                          " deals " + damage + " damage");
        Console.WriteLine("Player remaining health: " +
                          playerHealth);
    }
}