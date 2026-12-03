using System;
using System.IO;
using System.Text.Json;

// Settings data
public class GameSettings
{
    public int Volume { get; set; } = 100;
    public string GraphicsQuality { get; set; } = "Medium";
    public bool Fullscreen { get; set; } = false;
}

// Singleton SettingsManager
public sealed class SettingsManager
{
    private static readonly Lazy<SettingsManager> instance =
        new Lazy<SettingsManager>(() => new SettingsManager());

    public static SettingsManager Instance => instance.Value;

    private readonly string filePath = "settings.json";

    public GameSettings Settings { get; private set; }

    private SettingsManager()
    {
        Settings = new GameSettings();

        Console.WriteLine("[SettingsManager] Instance created.");
    }

    public void SetVolume(int volume)
    {
        Settings.Volume = Math.Clamp(volume, 0, 100);
    }

    public void SetGraphics(string quality)
    {
        Settings.GraphicsQuality = quality;
    }

    public void SetFullscreen(bool fullscreen)
    {
        Settings.Fullscreen = fullscreen;
    }

    // Save settings to JSON
    public void Save()
    {
        string json = JsonSerializer.Serialize(
            Settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(filePath, json);

        Console.WriteLine("Settings saved successfully.");
    }

    // Load settings from JSON
    public void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            Settings = JsonSerializer.Deserialize<GameSettings>(json)
                       ?? new GameSettings();

            Console.WriteLine("Settings loaded successfully.");
        }
        else
        {
            Console.WriteLine("Settings file not found.");
        }
    }

    public void ShowSettings()
    {
        Console.WriteLine("Volume: " + Settings.Volume + "%");
        Console.WriteLine("Graphics: " + Settings.GraphicsQuality);
        Console.WriteLine("Fullscreen: " + Settings.Fullscreen);
    }
}