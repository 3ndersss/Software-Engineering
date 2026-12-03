using System;

// Simulation of game UI buttons
public class GameUI
{
    public void AddScoreButton()
    {
        Console.WriteLine("[UI] Add score button pressed.");

        GameManager.Instance.AddScore(10);
    }

    public void BonusButton()
    {
        Console.WriteLine("[UI] Bonus button pressed.");

        GameManager.Instance.AddScore(50);
    }

    public void ShowScoreButton()
    {
        Console.WriteLine("[UI] Show score button pressed.");

        GameManager.Instance.ShowScore();
    }

    public void ResetButton()
    {
        Console.WriteLine("[UI] Reset button pressed.");

        GameManager.Instance.ResetScore();
    }
}