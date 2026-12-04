public interface IInputController { int ReadDirection(); }
// Legacy API reports separate key states.
public sealed class OldInputSystem(bool forward, bool backward)
{
    public bool GetKey(string key) => key switch { "W" => forward, "S" => backward, _ => false };
}
public sealed class LegacyInputAdapter(OldInputSystem input) : IInputController
{
    public int ReadDirection() => (input.GetKey("W") ? 1 : 0) - (input.GetKey("S") ? 1 : 0);
}
// Modern API provides a signed axis.
public sealed class NewInputSystem(int axis) : IInputController
{
    public int ReadDirection() => Math.Clamp(axis, -1, 1);
}
public sealed class Player(IInputController input)
{
    private IInputController controller = input;
    public int Position { get; private set; }
    public void SetInput(IInputController next) => controller = next;
    public void Move() { Position += controller.ReadDirection(); Console.WriteLine($"Player position: {Position}"); }
}
public interface IAudioPlayer { void PlaySound(string file); }
public sealed class LegacySoundSystem
{
    public void PlayWav(string file) => Console.WriteLine("Playing WAV file: " + file);
}
public sealed class AudioAdapter(LegacySoundSystem legacy) : IAudioPlayer
{
    public void PlaySound(string file)
    {
        if (!file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Only WAV supported");
        legacy.PlayWav(file);
    }
}
// Simulated APIs: no Unity or FMOD dependencies.
public sealed class UnityAudio { public void PlayClip(string clip) => Console.WriteLine("UnityAudio: " + clip); }
public sealed class FmodAudio { public void StartEvent(string path) => Console.WriteLine("FMOD event: " + path); }
public sealed class UnityAudioAdapter(UnityAudio api) : IAudioPlayer
{
    public void PlaySound(string file) => api.PlayClip(file);
}
public sealed class FmodAudioAdapter(FmodAudio api) : IAudioPlayer
{
    public void PlaySound(string file) => api.StartEvent("event:/" + Path.GetFileNameWithoutExtension(file));
}
