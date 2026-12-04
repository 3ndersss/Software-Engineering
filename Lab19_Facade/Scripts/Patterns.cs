// Ordered log shared by all subsystems.
public sealed class EventLog
{
    public List<string> Entries { get; } = new();
    public void Add(string message) { Entries.Add(message); Console.WriteLine(message); }
}
public sealed class AudioSystem(EventLog log)
{
    public void PlayMusic() => log.Add("Playing background music...");
    public void StopMusic() => log.Add("Stopping music...");
    public void PlayBattle() => log.Add("Battle sound started");
    public void StopBattle() => log.Add("Battle sound stopped");
}
public sealed class SaveSystem(EventLog log)
{
    public void SaveGame() => log.Add("Game saved!");
    public void LoadGame() => log.Add("Game loaded!");
}
public sealed class UISystem(EventLog log)
{
    public void ShowMainMenu() => log.Add("Main Menu displayed");
    public void ShowBattle() => log.Add("Battle UI displayed");
    public void ShowDamage(int amount) => log.Add($"Damage: {amount}");
    public void HideBattle() => log.Add("Battle UI hidden");
}
public sealed class AnalyticsSystem(EventLog log) { public void Track(string action) => log.Add("Analytics: " + action); }
public sealed class GameFacade(EventLog log)
{
    private readonly AudioSystem audio = new(log);
    private readonly SaveSystem save = new(log);
    private readonly UISystem ui = new(log);
    private readonly AnalyticsSystem analytics = new(log);
    public void StartGame() { audio.PlayMusic(); ui.ShowMainMenu(); save.LoadGame(); analytics.Track("StartGame"); log.Add("Game started through Facade"); }
    public void ExitGame() { save.SaveGame(); audio.StopMusic(); analytics.Track("ExitGame"); log.Add("Game exited through Facade"); }
}
public sealed class GameController(GameFacade game)
{
    public void Start() => game.StartGame();
    public void Exit() => game.ExitGame();
}
public sealed class AnimationSystem(EventLog log)
{
    public void Start() => log.Add("Battle animation started");
    public void Stop() => log.Add("Battle animation stopped");
}
public sealed class DamageSystem { public int Calculate(int attack, int defense) => Math.Max(0,attack-defense); }
public sealed class BattleFacade(EventLog log)
{
    private readonly AnimationSystem animation = new(log);
    private readonly AudioSystem audio = new(log);
    private readonly DamageSystem damage = new();
    private readonly UISystem ui = new(log);
    public int StartBattle(int attack, int defense)
    {
        log.Add("Battle started"); animation.Start(); audio.PlayBattle(); ui.ShowBattle();
        int amount = damage.Calculate(attack,defense); ui.ShowDamage(amount); return amount;
    }
    public void EndBattle() { animation.Stop(); audio.StopBattle(); ui.HideBattle(); log.Add("Battle ended"); }
}
