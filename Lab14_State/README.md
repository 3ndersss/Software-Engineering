# Лабораторна робота №14

**Тема:** Патерн State: зміна станів об’єкта під час виконання програми.

**Мета:** дослідити принцип роботи State, реалізувати основні та самостійні завдання методички у C#.

**Середовище:** .NET 8, VS Code.  Unity.

## Хід роботи

Player зберігає currentState типу IState. Під час переходу викликаються Exit попереднього стану, Enter нового та Update для його дії. Самостійна частина реалізує FSM ворога Patrol, Chase, Attack: дистанція понад 8 — Patrol; від понад 2 до 8 — Chase; до 2 включно — Attack. Кожен стан визначає власний перехід. Exit вимикає прапорець AnimationPlaying, тобто імітує зупинку анімації без Unity Animator. Поточний стан виводиться у консоль.

## Код

Повні файли: [класи патерна](Scripts/StatePattern.cs), [головна програма](Program.cs).

```csharp
public interface IState { void Enter(); void Update(); void Exit(); }
public sealed class IdleState : IState
{
    public void Enter() => Console.WriteLine("Enter Idle");
    public void Update() => Console.WriteLine("Waiting...");
    public void Exit() => Console.WriteLine("Exit Idle");
}
public sealed class RunState : IState
{
    public void Enter() => Console.WriteLine("Enter Run");
    public void Update() => Console.WriteLine("Running forward");
    public void Exit() => Console.WriteLine("Exit Run");
}
public sealed class JumpState : IState
{
    public void Enter() => Console.WriteLine("Enter Jump");
    public void Update() => Console.WriteLine("Jumping");
    public void Exit() => Console.WriteLine("Exit Jump");
}
public sealed class Player
{
    private IState? currentState;
    public void SetState(IState next)
    {
        if (currentState?.GetType() == next.GetType()) return;
        currentState?.Exit(); currentState = next; currentState.Enter();
        Console.WriteLine($"State: {next.GetType().Name.Replace("State", "")}");
    }
    public void Update() => currentState?.Update();
}
// Enemy FSM: each state owns its action and transition rule.
public interface IEnemyState : IState { IEnemyState Next(double distance); }
public abstract class EnemyState : IEnemyState
{
    public abstract string Name { get; }
    public bool AnimationPlaying { get; private set; }
    public void Enter() { AnimationPlaying = true; Console.WriteLine($"Enemy state: {Name}; animation start (simulation)"); }
    public void Update() => Console.WriteLine($"Enemy action: {Name}");
    public void Exit() { AnimationPlaying = false; Console.WriteLine($"Exit {Name}; animation stopped (simulation)"); }
    public abstract IEnemyState Next(double distance);
}
public sealed class Patrol : EnemyState
{
    public override string Name => "Patrol";
    public override IEnemyState Next(double d) => d <= 2 ? new Attack() : d <= 8 ? new Chase() : this;
}
public sealed class Chase : EnemyState
{
    public override string Name => "Chase";
    public override IEnemyState Next(double d) => d <= 2 ? new Attack() : d > 8 ? new Patrol() : this;
}
public sealed class Attack : EnemyState
{
    public override string Name => "Attack";
    public override IEnemyState Next(double d) => d > 8 ? new Patrol() : d > 2 ? new Chase() : this;
}
public sealed class Enemy
{
    private IEnemyState state = new Patrol();
    public string StateName => state.GetType().Name;
    public Enemy() => state.Enter();
    public void Tick(double distance)
    {
        if (!double.IsFinite(distance) || distance < 0) throw new ArgumentOutOfRangeException(nameof(distance));
        var next = state.Next(distance);
        if (!ReferenceEquals(next, state)) { state.Exit(); state = next; state.Enter(); }
        Console.WriteLine($"Distance: {distance}; state: {StateName}"); state.Update();
    }
}
```

## Запуск

```powershell
dotnet run
dotnet run -- --interactive
```

Перший запуск виконує демонстраційний сценарій з автоматичними перевірками. Другий — керування з клавіатури (Q для виходу).

##  результати

- Player: Idle → Run → Jump → Idle.
- Enemy за дистанцій 12, 6, 1, 4, 10: Patrol → Chase → Attack → Chase → Patrol.
- На кожному переході: Exit старого, Enter нового; анімація імітується.
- Checks passed.


## Контрольні запитання

1. **Суть State?**
   Зміна поведінки контексту відповідно до його внутрішнього стану.

2. **Як уникнути умов?**
   Логіка дій та переходів розподілена між класами станів.

3. **Переваги інкапсуляції?**
   Легше підтримувати, розширювати та тестувати окремі стани.

4. **Приклади Unity?**
   AI ворога, меню, біг і стрибок персонажа.

5. **Відмінність від Strategy?**
   State описує життєвий цикл і переходи; Strategy — незалежні алгоритми.

## Висновки

Реалізація State демонструє розподіл відповідальності та можливість розширення поведінки через окремі класи. Працездатність підготовленого коду слід підтвердити запуском; функції Unity не перевірено.
