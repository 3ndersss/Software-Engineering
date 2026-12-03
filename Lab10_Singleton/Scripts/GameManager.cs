using System;

// Singleton GameManager
public sealed class GameManager
{
    private static readonly Lazy<GameManager> instance =
        new Lazy<GameManager>(() => new GameManager());

    public static GameManager Instance => instance.Value;

    public int Score { get; private set; }

    // Private constructor
    private GameManager()
    {
        Score = 0;
        Console.WriteLine("[GameManager] Instance created.");
    }

    public void AddScore(int value)
    {
        Score += value;

        Console.WriteLine("Score added: +" + value);
    }

    public void ResetScore()
    {
        Score = 0;

        Console.WriteLine("Score reset.");
    }

    public void ShowScore()
    {
        Console.WriteLine("Current score: " + Score);
    }
}