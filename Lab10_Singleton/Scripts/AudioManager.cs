using System;

// Singleton AudioManager
public sealed class AudioManager
{
    private static readonly Lazy<AudioManager> instance =
        new Lazy<AudioManager>(() => new AudioManager());

    public static AudioManager Instance => instance.Value;

    public int Volume { get; private set; }
    public string CurrentTrack { get; private set; }
    public bool IsPlaying { get; private set; }

    private AudioManager()
    {
        Volume = 100;
        CurrentTrack = "None";
        IsPlaying = false;

        Console.WriteLine("[AudioManager] Instance created.");
    }

    public void PlayMusic(string track)
    {
        CurrentTrack = track;
        IsPlaying = true;

        Console.WriteLine("Playing music: " + track);
    }

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);

        Console.WriteLine("Music volume: " + Volume + "%");
    }

    public void StopMusic()
    {
        IsPlaying = false;

        Console.WriteLine("Music stopped.");
    }

    public void ShowInfo()
    {
        Console.WriteLine("Current track: " + CurrentTrack);
        Console.WriteLine("Volume: " + Volume + "%");
        Console.WriteLine("Is playing: " + IsPlaying);
    }
}