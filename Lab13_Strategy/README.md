# Лабораторна робота №13

**Тема:** Патерн Strategy: зміна поведінки об’єктів під час виконання.

**Мета:** дослідити принцип роботи Strategy, реалізувати основні та самостійні завдання методички у C#.

**Середовище:** .NET 8, VS Code.  Unity.


## Хід роботи

Контекст Player використовує IAttackStrategy. MeleeAttack, RangedAttack, MagicAttack та додаткова IceAttack інкапсулюють алгоритми. Перемикання відбувається через SetStrategy, без зміни класу Player. У самостійній частині Enemy має IMovementStrategy; SlowMovement, FastMovement, DashMovement повертають крок 1, 3, 6 умовних одиниць. Інтерактивний режим дозволяє змінювати атаку та рух під час запуску. Умови вибору є лише в клієнті, а не в алгоритмах контексту.

## Код

Повні файли: [класи патерна](Scripts/StrategyPattern.cs), [головна програма](Program.cs).

```csharp
public interface IAttackStrategy { void Attack(); }
public sealed class MeleeAttack : IAttackStrategy { public void Attack() => Console.WriteLine("Player attacks with sword!"); }
public sealed class RangedAttack : IAttackStrategy { public void Attack() => Console.WriteLine("Player shoots an arrow!"); }
public sealed class MagicAttack : IAttackStrategy { public void Attack() => Console.WriteLine("Player casts a fireball!"); }
// Extension: no changes to Player.
public sealed class IceAttack : IAttackStrategy { public void Attack() => Console.WriteLine("Player casts ice spell!"); }
public sealed class Player
{
    private IAttackStrategy attackStrategy = new MeleeAttack();
    public void SetStrategy(IAttackStrategy strategy) { attackStrategy = strategy; Console.WriteLine($"Strategy: {strategy.GetType().Name}"); }
    public void Attack() => attackStrategy.Attack();
}
public interface IMovementStrategy { double Step(); }
public sealed class SlowMovement : IMovementStrategy { public double Step() => 1; }
public sealed class FastMovement : IMovementStrategy { public double Step() => 3; }
public sealed class DashMovement : IMovementStrategy { public double Step() => 6; }
public sealed class Enemy
{
    private IMovementStrategy strategy;
    public string Name { get; }
    public double Position { get; private set; }
    public Enemy(string name, IMovementStrategy strategy) { Name = name; this.strategy = strategy; }
    public void SetStrategy(IMovementStrategy next) { strategy = next; Console.WriteLine($"{Name}: {next.GetType().Name}"); }
    public void Move() { Position += strategy.Step(); Console.WriteLine($"{Name} position: {Position}"); }
}
```

## Запуск

```powershell
dotnet run
dotnet run -- --interactive
```

Перший запуск виконує демонстраційний сценарій з автоматичними перевірками. Другий — керування з клавіатури (Q для виходу).

## Очікувані результати

- Чотири різні повідомлення атаки (меч, стріла, вогонь, лід).
- Позиції Goblin = 1, Troll = 3, Orc = 6.
- Після перемикання Goblin на DashMovement: позиція 7.
- Checks passed.


## Контрольні запитання

1. **Суть Strategy?**
   Інкапсуляція взаємозамінних алгоритмів.

2. **Як зменшує кількість умов?**
   Контекст делегує поведінку через інтерфейс замість розгалужень за типом.

3. **Застосування в іграх?**
   Атаки, пересування, пошук шляху.

4. **Відмінність від State?**
   Strategy вибирає алгоритм; State описує поведінку та переходи внутрішніх станів.

5. **Переваги інтерфейсів?**
   Слабка зв’язність, підміна алгоритмів, простіше тестування.

## Висновки

Реалізація Strategy демонструє розподіл відповідальності та можливість розширення поведінки через окремі класи. Працездатність підготовленого коду слід підтвердити запуском; функції Unity не перевірено.
