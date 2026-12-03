using System;

// Common weapon interface
public interface IWeapon
{
    void Attack();
    void ShowInfo();
}

// Sword
public class Sword : IWeapon
{
    public void Attack()
    {
        Console.WriteLine("Swing sword! Damage: 35");
    }

    public void ShowInfo()
    {
        Console.WriteLine("Weapon: Sword");
        Console.WriteLine("Range: 2 meters");
        Console.WriteLine("Effect: Melee attack");
    }
}

// Bow
public class Bow : IWeapon
{
    public void Attack()
    {
        Console.WriteLine("Shoot arrow! Damage: 25");
    }

    public void ShowInfo()
    {
        Console.WriteLine("Weapon: Bow");
        Console.WriteLine("Range: 30 meters");
        Console.WriteLine("Effect: Ranged attack");
    }
}

// Magic projectile
public class MagicBall : IWeapon
{
    public void Attack()
    {
        Console.WriteLine("Cast magic ball! Damage: 50");
    }

    public void ShowInfo()
    {
        Console.WriteLine("Weapon: Magic Ball");
        Console.WriteLine("Range: 20 meters");
        Console.WriteLine("Effect: Magic explosion");
    }
}

// Weapon creation factory
public class WeaponFactory
{
    public static IWeapon CreateWeapon(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "sword" => new Sword(),
            "bow" => new Bow(),
            "magicball" => new MagicBall(),
            _ => throw new ArgumentException("Unknown weapon")
        };
    }
}