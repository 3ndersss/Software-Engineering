using System;

// Singleton pattern
public sealed class GameManager
{
    private static readonly GameManager instance =
        new GameManager();

    public static GameManager Instance
    {
        get { return instance; }
    }

    public int Score { get; private set; }

    // Private constructor
    private GameManager()
    {
        Score = 0;
    }

    public void AddScore(int value)
    {
        Score += value;
    }

    public void ShowScore()
    {
        Console.WriteLine("Current score: " + Score);
    }
}

// First game component
public class CoinCollector
{
    public void CollectCoin()
    {
        GameManager.Instance.AddScore(10);
        Console.WriteLine("Coin collected: +10 points");
    }
}

// Second game component
public class EnemyReward
{
    public void DefeatEnemy()
    {
        GameManager.Instance.AddScore(50);
        Console.WriteLine("Enemy defeated: +50 points");
    }
}