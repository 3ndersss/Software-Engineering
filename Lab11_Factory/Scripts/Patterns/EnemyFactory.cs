using System;
using System.Collections.Generic;

// Common enemy interface
public interface IEnemy
{
    void Attack();
}

// Concrete products
public class Goblin : IEnemy
{
    public void Attack()
    {
        Console.WriteLine("Goblin attacks! Damage: 15");
    }
}

public class Troll : IEnemy
{
    public void Attack()
    {
        Console.WriteLine("Troll smashes! Damage: 40");
    }
}

// Additional enemy
public class Orc : IEnemy
{
    public void Attack()
    {
        Console.WriteLine("Orc swings an axe! Damage: 30");
    }
}

// Abstract creator
public abstract class EnemyFactory
{
    public abstract IEnemy CreateEnemy();
}

// Concrete factories
public class GoblinFactory : EnemyFactory
{
    public override IEnemy CreateEnemy()
    {
        return new Goblin();
    }
}

public class TrollFactory : EnemyFactory
{
    public override IEnemy CreateEnemy()
    {
        return new Troll();
    }
}

public class OrcFactory : EnemyFactory
{
    public override IEnemy CreateEnemy()
    {
        return new Orc();
    }
}

// Extensible enemy spawner
public class EnemySpawner
{
    private readonly Dictionary<string, EnemyFactory> factories =
        new Dictionary<string, EnemyFactory>(
            StringComparer.OrdinalIgnoreCase);

    public void Register(string type, EnemyFactory factory)
    {
        factories[type] = factory;
    }

    public IEnemy CreateEnemy(string type)
    {
        if (factories.TryGetValue(type, out var factory))
        {
            Console.WriteLine("Enemy spawned: " + type);
            return factory.CreateEnemy();
        }

        throw new ArgumentException("Unknown enemy: " + type);
    }
}