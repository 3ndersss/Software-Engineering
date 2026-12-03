using System;

public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== SettingsManager Singleton ===");

        SettingsManager settings1 = SettingsManager.Instance;
        SettingsManager settings2 = SettingsManager.Instance;

        Console.WriteLine(
            "Same instance: " +
            object.ReferenceEquals(settings1, settings2));

        Console.WriteLine("\n=== Initial Settings ===");

        settings1.ShowSettings();

        Console.WriteLine("\n=== Change Settings ===");

        settings1.SetVolume(65);
        settings1.SetGraphics("High");
        settings1.SetFullscreen(true);

        settings2.ShowSettings();

        Console.WriteLine("\n=== Save Settings ===");

        settings1.Save();

        Console.WriteLine("\n=== Temporary Changes ===");

        settings1.SetVolume(20);
        settings1.SetGraphics("Low");
        settings1.SetFullscreen(false);

        settings1.ShowSettings();

        Console.WriteLine("\n=== Load Saved Settings ===");

        settings2.Load();
        settings2.ShowSettings();

        Console.WriteLine("\n=== Apply Audio Settings ===");

        AudioManager.Instance.SetVolume(
            settings2.Settings.Volume);

        AudioManager.Instance.ShowInfo();

        Console.WriteLine("\n=== Singleton Managers ===");

        Console.WriteLine("GameManager: Active");
        Console.WriteLine("AudioManager: Active");
        Console.WriteLine("SettingsManager: Active");
    }
}