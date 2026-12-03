using System;
using System.Collections.Generic;

// Damageable interface
public interface IDamageable
{
    void TakeDamage(int amount);
}

// Enemy implementation
public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine($"Enemy took {amount} damage!");
    }
}

// Player implementation
public class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine($"Player lost {amount} HP!");
    }
}

// Boss implementation
public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine($"Boss took {amount} damage!");
        Console.WriteLine("Boss enraged!");
    }
}

// Abstract weapon class
public abstract class Weapon
{
    protected string name;

    public Weapon(string name)
    {
        this.name = name;
    }

    public abstract void Attack();

    public void ShowInfo()
    {
        Console.WriteLine("Weapon: " + name);
    }
}

// Sword class
public class Sword : Weapon
{
    public Sword() : base("Steel Sword")
    {
    }

    public override void Attack()
    {
        Console.WriteLine("Swing sword!");
    }
}

// Bow class
public class Bow : Weapon
{
    public Bow() : base("Longbow")
    {
    }

    public override void Attack()
    {
        Console.WriteLine("Shoot arrow!");
    }
}

// Movement interface
public interface IMovable
{
    void Move();
}

// Attack interface
public interface IAttackable
{
    void Attack();
}

// Implementation of multiple interfaces
public class Character : IMovable, IAttackable
{
    public void Move()
    {
        Console.WriteLine("Character is moving.");
    }

    public void Attack()
    {
        Console.WriteLine("Character attacks the enemy!");
    }
}

// Main demonstration
public class Lab8_Interfaces
{
    public static void Run()
    {
        Console.WriteLine("=== Interface Implementation ===");

        Enemy enemy = new Enemy();
        Player player = new Player();
        Boss boss = new Boss();

        enemy.TakeDamage(25);
        player.TakeDamage(15);
        boss.TakeDamage(50);

        Console.WriteLine("\n=== Interface Polymorphism ===");

        List<IDamageable> objects = new List<IDamageable>
        {
            player,
            enemy,
            boss
        };

        foreach (IDamageable obj in objects)
        {
            obj.TakeDamage(30);
        }

        Console.WriteLine("\n=== Abstract Class ===");

        Sword sword = new Sword();
        Bow bow = new Bow();

        sword.ShowInfo();
        sword.Attack();

        bow.ShowInfo();
        bow.Attack();

        Console.WriteLine("\n=== Weapon Polymorphism ===");

        Weapon[] weapons = { sword, bow };

        foreach (Weapon weapon in weapons)
        {
            weapon.ShowInfo();
            weapon.Attack();
        }

        Console.WriteLine("\n=== Multiple Interfaces ===");

        Character character = new Character();

        IMovable movable = character;
        IAttackable attackable = character;

        movable.Move();
        attackable.Attack();
    }
}