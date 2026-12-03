using System;

// Simulation of scene loading
public class SceneManager
{
    public GameUI LoadScene(string sceneName)
    {
        Console.WriteLine("Loading scene: " + sceneName);

        GameManager manager = GameManager.Instance;

        Console.WriteLine("GameManager is available.");
        Console.WriteLine("Saved score: " + manager.Score);

        return new GameUI();
    }
}