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
