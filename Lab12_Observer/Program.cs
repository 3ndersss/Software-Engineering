var player = new Player(); var ui = new HealthUI(); var audio = new AudioManager(); var stats = new ItemStatistics();
player.OnHealthChanged += ui.UpdateHealth;
player.OnHealthChanged += audio.PlayDamage;
player.OnHealthChanged += hp => Console.WriteLine($"[LOG] Health changed: {hp}");
player.OnItemCollected += item => Console.WriteLine($"[UI] Item collected: {item}");
player.OnItemCollected += audio.PlayPickup;
player.OnItemCollected += stats.Update;
player.OnItemCollected += item => Console.WriteLine($"[LOG] Item collected: {item}");
void Demo()
{
    player.TakeDamage(10); player.TakeDamage(20);
    if (ui.LastHealth != 70) throw new Exception("Health notification failed");
    player.CollectItem("Coin"); player.CollectItem("Potion");
    if (stats.Count != 2) throw new Exception("Item count failed");
    player.OnHealthChanged -= audio.PlayDamage;
    Console.WriteLine("Audio unsubscribed"); player.TakeDamage(5);
    Benchmark.Run(); Console.WriteLine("Checks passed");
}
if (!args.Contains("--interactive")) Demo();
else
{
    Console.WriteLine("D - damage 10; I - collect coin; B - benchmark; Q - exit");
    while (true)
    {
        var key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Q) break;
        if (key == ConsoleKey.D) player.TakeDamage(10);
        if (key == ConsoleKey.I) player.CollectItem("Coin");
        if (key == ConsoleKey.B) Benchmark.Run();
    }
}
