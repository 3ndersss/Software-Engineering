using System;

// Base class
public class Character
{
    protected string name;
    protected int health;

    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Name: {name}, Health: {health}");
    }

    public virtual void Action()
    {
        Console.WriteLine($"{name} performs an action.");
    }
}

// Derived class Warrior
public class Warrior : Character
{
    private int strength;

    public Warrior(string name, int health, int strength)
        : base(name, health)
    {
        this.strength = strength;
    }

    public void Attack()
    {
        Console.WriteLine($"{name} attacks! Strength: {strength}");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine("Strength: " + strength);
    }

    public override void Action()
    {
        Attack();
    }
}

// Derived class Mage
public class Mage : Character
{
    private int mana;

    public Mage(string name, int health, int mana)
        : base(name, health)
    {
        this.mana = mana;
    }

    public void CastSpell()
    {
        Console.WriteLine($"{name} casts a spell! Mana: {mana}");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine("Mana: " + mana);
    }

    public override void Action()
    {
        CastSpell();
    }
}

// Additional class Healer
public class Healer : Character
{
    private int healingPower;

    public Healer(string name, int health, int healingPower)
        : base(name, health)
    {
        this.healingPower = healingPower;
    }

    public void Heal()
    {
        Console.WriteLine(
            $"{name}: Healing ally... Power: {healingPower}");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine("Healing power: " + healingPower);
    }

    public override void Action()
    {
        Heal();
    }
}

// Main demonstration
public class Lab7_Inheritance
{
    public static void Run()
    {
        Warrior warrior = new Warrior("Arthur", 150, 40);
        Mage mage = new Mage("Merlin", 80, 120);
        Healer healer = new Healer("Luna", 100, 35);

        Console.WriteLine("=== Warrior Object ===");
        warrior.ShowInfo();
        warrior.Attack();

        Console.WriteLine("\n=== Mage Object ===");
        mage.ShowInfo();
        mage.CastSpell();

        Console.WriteLine("\n=== Base Class Reference ===");

        Character character = warrior;
        character.Action();

        Console.WriteLine("\n=== Polymorphism ===");

        Character[] characters = { warrior, mage };

        foreach (Character c in characters)
        {
            c.Action();
        }

        Console.WriteLine("\n=== Additional Task: Healer ===");

        healer.ShowInfo();
        healer.Heal();

        Console.WriteLine("\n=== All Characters ===");

        Character[] team = { warrior, mage, healer };

        foreach (Character c in team)
        {
            c.ShowInfo();
            c.Action();
            Console.WriteLine();
        }
    }
}