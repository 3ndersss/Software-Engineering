using System;

public class Lab9_Patterns
{
    public static void Run()
    {
        Console.WriteLine("=== Singleton Pattern ===");

        GameManager manager1 = GameManager.Instance;
        GameManager manager2 = GameManager.Instance;

        Console.WriteLine(
            "Same instance: " +
            object.ReferenceEquals(manager1, manager2));

        CoinCollector collector = new CoinCollector();
        EnemyReward reward = new EnemyReward();

        collector.CollectCoin();
        reward.DefeatEnemy();

        manager1.ShowScore();
        manager2.ShowScore();

        Console.WriteLine("\n=== Direct Interaction ===");

        DirectInteraction direct = new DirectInteraction();
        direct.PickUpItem("Gold Coin");

        Console.WriteLine("\n=== Observer Pattern ===");

        EventManager eventManager = new EventManager();

        GameUI ui = new GameUI();
        GameLogger logger = new GameLogger();

        eventManager.Subscribe(ui);
        eventManager.Subscribe(logger);

        Inventory inventory = new Inventory(eventManager);

        inventory.PickUpItem("Health Potion");
        inventory.PickUpItem("Magic Sword");

        Console.WriteLine("\n=== Unsubscribe Test ===");

        eventManager.Unsubscribe(ui);

        Console.WriteLine("UI unsubscribed.");

        inventory.PickUpItem("Shield");

        Console.WriteLine("\n=== Observer Re-subscribe ===");

        eventManager.Subscribe(ui);

        inventory.PickUpItem("Treasure Chest");
    }
}