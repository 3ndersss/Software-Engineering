using System;

public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: AudioManager Singleton ===");

        AudioManager audio1 = AudioManager.Instance;
        AudioManager audio2 = AudioManager.Instance;

        Console.WriteLine(
            "Same instance: " +
            object.ReferenceEquals(audio1, audio2));

        audio1.PlayMusic("Main Theme");
        audio1.SetVolume(75);

        audio2.ShowSettings();

        Console.WriteLine("\n=== Task 2: Achievement Observer ===");

        AchievementSystem achievements =
            new AchievementSystem();

        AchievementUI ui = new AchievementUI();
        AchievementLogger logger = new AchievementLogger();

        achievements.Subscribe(ui);
        achievements.Subscribe(logger);

        achievements.UnlockAchievement("First Victory");
        achievements.UnlockAchievement("Treasure Hunter");
        achievements.UnlockAchievement("Level 10");

        Console.WriteLine("\n=== Duplicate Achievement Test ===");

        achievements.UnlockAchievement("First Victory");

        Console.WriteLine("\n=== Unsubscribe Test ===");

        achievements.Unsubscribe(ui);

        achievements.UnlockAchievement("Master Warrior");

        Console.WriteLine("\n=== Task 3: Useful Design Patterns ===");

        Console.WriteLine(
            "Singleton: centralized game management.");

        Console.WriteLine(
            "Observer: event notifications and UI updates.");

        Console.WriteLine(
            "Factory: creation of enemies and game objects.");
    }
}