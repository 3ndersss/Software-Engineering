using System;

public class Lab11_Factory
{
    public static void Run()
    {
        Console.WriteLine("=== Factory Method Pattern ===");

        EnemySpawner spawner = new EnemySpawner();

        spawner.Register("Goblin", new GoblinFactory());
        spawner.Register("Troll", new TrollFactory());

        Console.WriteLine("\n=== Spawn Goblin ===");

        IEnemy goblin = spawner.CreateEnemy("Goblin");
        goblin.Attack();

        Console.WriteLine("\n=== Spawn Troll ===");

        IEnemy troll = spawner.CreateEnemy("Troll");
        troll.Attack();

        Console.WriteLine("\n=== Factory Extension ===");

        // Register a new enemy without changing EnemySpawner
        spawner.Register("Orc", new OrcFactory());

        Console.WriteLine("New enemy factory registered.");

        IEnemy orc = spawner.CreateEnemy("Orc");
        orc.Attack();

        Console.WriteLine("\n=== Multiple Enemies ===");

        string[] enemyTypes = { "Goblin", "Troll", "Orc" };

        foreach (string type in enemyTypes)
        {
            IEnemy enemy = spawner.CreateEnemy(type);
            enemy.Attack();
        }

        Console.WriteLine("\n=== Unknown Enemy Test ===");

        try
        {
            spawner.CreateEnemy("Dragon");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error handled: " + ex.Message);
        }

        Console.WriteLine("\n=== Weapon Factory ===");

        string[] weaponTypes =
        {
            "Sword", "Bow", "MagicBall"
        };

        foreach (string type in weaponTypes)
        {
            IWeapon weapon = WeaponFactory.CreateWeapon(type);

            weapon.ShowInfo();
            weapon.Attack();

            Console.WriteLine();
        }

        Console.WriteLine("\n=== Interactive Weapon Selection ===");

        while (true)
        {
            Console.WriteLine("\n1 - Sword");
            Console.WriteLine("2 - Bow");
            Console.WriteLine("3 - Magic Ball");
            Console.WriteLine("0 - Exit");

            Console.Write("Select weapon: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
                break;

            string? type = choice switch
            {
                "1" => "Sword",
                "2" => "Bow",
                "3" => "MagicBall",
                _ => null
            };

            if (type == null)
            {
                Console.WriteLine("Invalid selection.");
                continue;
            }

            IWeapon selected =
                WeaponFactory.CreateWeapon(type);

            selected.ShowInfo();
            selected.Attack();
        }

        Console.WriteLine("\nFactory demonstration completed.");
    }
}