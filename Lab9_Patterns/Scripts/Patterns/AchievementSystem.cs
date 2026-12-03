using System;
using System.Collections.Generic;

// Achievement observer interface
public interface IAchievementObserver
{
    void OnAchievementUnlocked(string achievement);
}

// Achievement event publisher
public class AchievementSystem
{
    private readonly List<IAchievementObserver> observers =
        new List<IAchievementObserver>();

    private readonly HashSet<string> unlocked =
        new HashSet<string>();

    public void Subscribe(IAchievementObserver observer)
    {
        if (!observers.Contains(observer))
        {
            observers.Add(observer);
        }
    }

    public void Unsubscribe(IAchievementObserver observer)
    {
        observers.Remove(observer);
    }

    public void UnlockAchievement(string achievement)
    {
        if (!unlocked.Add(achievement))
        {
            Console.WriteLine(
                "Achievement already unlocked: " + achievement);

            return;
        }

        foreach (IAchievementObserver observer in observers)
        {
            observer.OnAchievementUnlocked(achievement);
        }
    }
}

// UI observer
public class AchievementUI : IAchievementObserver
{
    public void OnAchievementUnlocked(string achievement)
    {
        Console.WriteLine("[UI] Achievement unlocked: " +
                          achievement);
    }
}

// Logger observer
public class AchievementLogger : IAchievementObserver
{
    public void OnAchievementUnlocked(string achievement)
    {
        Console.WriteLine("[LOG] New achievement: " +
                          achievement);
    }
}