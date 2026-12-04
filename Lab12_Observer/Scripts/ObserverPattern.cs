using System.Diagnostics;

public sealed class Player
{
    public int Health { get; private set; } = 100;
    public event Action<int>? OnHealthChanged;
    public event Action<string>? OnItemCollected;
    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        int next = Math.Max(0, Health - amount);
        if (next == Health) return;
        Health = next;
        OnHealthChanged?.Invoke(Health);
    }
    public void CollectItem(string item) => OnItemCollected?.Invoke(item);
}
public sealed class HealthUI
{
    public int LastHealth { get; private set; } = 100;
    public void UpdateHealth(int hp) { LastHealth = hp; Console.WriteLine($"[UI] Health: {hp}"); }
}
public sealed class AudioManager
{
    public void PlayDamage(int hp) => Console.WriteLine("[Audio] damage sound (simulation)");
    public void PlayPickup(string item) => Console.WriteLine($"[Audio] pickup sound: {item} (simulation)");
}
public sealed class ItemStatistics
{
    public int Count { get; private set; }
    public void Update(string item) { Count++; Console.WriteLine($"[Statistics] Items: {Count}"); }
}
public static class Benchmark
{
    private sealed class Counter
    {
        public long Value;
        public void Add(int value) => Value += value;
    }
    private sealed class Publisher
    {
        public event Action<int>? Changed;
        public void Notify(int value) => Changed?.Invoke(value);
    }
    public static void Run()
    {
        const int n = 100000;
        var direct = new Counter(); var observed = new Counter();
        var publisher = new Publisher(); publisher.Changed += observed.Add;
        // Warm up both paths; no console output inside timed loops.
        direct.Add(1); publisher.Notify(1);
        var timer = Stopwatch.StartNew();
        for (int i = 0; i < n; i++) direct.Add(1);
        timer.Stop(); double d = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        for (int i = 0; i < n; i++) publisher.Notify(1);
        timer.Stop(); double e = timer.Elapsed.TotalMilliseconds;
        if (direct.Value != observed.Value) throw new Exception("Benchmark mismatch");
        Console.WriteLine($"Direct: {d:F3} ms; Event: {e:F3} ms; N={n}");
    }
}
