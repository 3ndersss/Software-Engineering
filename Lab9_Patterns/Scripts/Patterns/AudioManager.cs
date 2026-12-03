using System;

// Singleton audio manager
public sealed class AudioManager
{
    private static readonly AudioManager instance =
        new AudioManager();

    public static AudioManager Instance => instance;

    public int Volume { get; private set; }
    public string CurrentTrack { get; private set; }

    private AudioManager()
    {
        Volume = 100;
        CurrentTrack = "None";
    }

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);

        Console.WriteLine("Volume: " + Volume + "%");
    }

    public void PlayMusic(string track)
    {
        CurrentTrack = track;

        Console.WriteLine("Playing: " + CurrentTrack);
    }

    public void ShowSettings()
    {
        Console.WriteLine("Current track: " + CurrentTrack);
        Console.WriteLine("Current volume: " + Volume + "%");
    }
}