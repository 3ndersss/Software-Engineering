# Лабораторна робота №12

**Тема:** Патерн Observer: система подій і підписок у іграх.

**Мета:** дослідити принцип роботи Observer, реалізувати основні та самостійні завдання методички у C#.

**Середовище:** .NET 8, VS Code.  Unity.



## Хід роботи

Видавець Player повідомляє підписників через події `OnHealthChanged` та `OnItemCollected`. HealthUI отримує HP, AudioManager імітує звук, ItemStatistics рахує предмети, лог записує події. Відписка `-=` припиняє звукові повідомлення. Benchmark порівнює прямий виклик та подію з одним підписником за 100 000 однакових операцій, без виведення в циклі; час залежить від середовища. Це не доказ переваги одного підходу за швидкістю.

Самостійна робота: підбір Coin і Potion сповіщає UI, звук, статистику та журнал. Клавіші D, I, B, Q доступні в інтерактивному режимі.

## Код

Повні файли: [класи патерна](Scripts/ObserverPattern.cs), [головна програма](Program.cs).

```csharp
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
```

## Запуск

```powershell
dotnet run
dotnet run -- --interactive
```

Перший запуск виконує демонстраційний сценарій з автоматичними перевірками. Другий — керування з клавіатури (Q для виходу).

## Очікувані результати

- HP: 90, 70; після відписки звуку — 65.
- Предмети: Coin, Potion; лічильник 2.
- Benchmark: два виміряні значення часу у мс (не задані наперед).
- Checks passed.

Дані наведено як очікування для перевірки, а не як підтверджений лог.

## Контрольні запитання

1. **У чому суть Observer?**
   Один видавець сповіщає багатьох підписників про зміни.

2. **Ролі видавця і підписників?**
   Видавець генерує подію; підписники реагують на неї.

3. **Переваги подій у Unity?**
   Компоненти не залежать від конкретних реалізацій один одного.

4. **Як і навіщо відписуватися?**
   Оператором -=, у Unity зазвичай в OnDisable; це запобігає зайвим викликам та утриманню посилань.

5. **Приклади?**
   Зміни HP, інвентар, досягнення, оновлення UI.

## Висновки

Реалізація Observer демонструє розподіл відповідальності та можливість розширення поведінки через окремі класи. Працездатність підготовленого коду слід підтвердити запуском; функції Unity не перевірено.
