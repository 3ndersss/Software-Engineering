static void Check(bool ok) { if (!ok) throw new Exception("Test failed"); }
Console.WriteLine("=== Input Adapter ===");
var player = new Player(new LegacyInputAdapter(new OldInputSystem(true, false)));
Console.WriteLine("Legacy input: Forward"); player.Move(); Check(player.Position == 1);
player.SetInput(new NewInputSystem(1));
Console.WriteLine("New input: Forward"); player.Move(); Check(player.Position == 2);
player.SetInput(new LegacyInputAdapter(new OldInputSystem(false, true)));
Console.WriteLine("Legacy input: Backward"); player.Move(); Check(player.Position == 1);
Check(new LegacyInputAdapter(new OldInputSystem(true,true)).ReadDirection() == 0);
Console.WriteLine("=== Audio Adapter ===");
IAudioPlayer[] audio = { new AudioAdapter(new LegacySoundSystem()), new UnityAudioAdapter(new UnityAudio()), new FmodAudioAdapter(new FmodAudio()) };
foreach (var system in audio) system.PlaySound("battle_theme.wav");
try { audio[0].PlaySound("music.mp3"); throw new Exception("Expected rejection"); }
catch (ArgumentException ex) { Console.WriteLine("Handled: " + ex.Message); }
Console.WriteLine("All checks passed.");
