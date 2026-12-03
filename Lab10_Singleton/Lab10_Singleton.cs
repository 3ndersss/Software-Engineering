using System;

public class Lab10_Singleton
{
    public static void Run()
    {
        Console.WriteLine("=== GameManager Singleton ===");

        GameManager manager1 = GameManager.Instance;
        GameManager manager2 = GameManager.Instance;

        Console.WriteLine(
            "Same instance: " +
            object.ReferenceEquals(manager1, manager2));

        Console.WriteLine("\n=== First Scene ===");

        SceneManager sceneManager = new SceneManager();

        GameUI ui1 = sceneManager.LoadScene("Level_1");

        ui1.AddScoreButton();
        ui1.AddScoreButton();
        ui1.BonusButton();
        ui1.ShowScoreButton();

        Console.WriteLine("\n=== Scene Reload ===");

        GameUI ui2 = sceneManager.LoadScene("Level_1");

        Console.WriteLine(
            "Same GameManager after reload: " +
            object.ReferenceEquals(
                manager1, GameManager.Instance));

        ui2.ShowScoreButton();

        Console.WriteLine("\n=== Second Scene ===");

        GameUI ui3 = sceneManager.LoadScene("Level_2");

        ui3.AddScoreButton();
        ui3.ShowScoreButton();

        Console.WriteLine("\n=== AudioManager Singleton ===");

        AudioManager audio1 = AudioManager.Instance;
        AudioManager audio2 = AudioManager.Instance;

        Console.WriteLine(
            "Same audio instance: " +
            object.ReferenceEquals(audio1, audio2));

        audio1.PlayMusic("Background Theme");
        audio1.SetVolume(70);

        audio2.ShowInfo();

        Console.WriteLine("\n=== Multiple Singletons ===");

        GameManager.Instance.ShowScore();
        AudioManager.Instance.ShowInfo();

        Console.WriteLine("\n=== Reset Score Test ===");

        ui3.ResetButton();
        ui3.ShowScoreButton();
    }
}