using System;

// Interaction interface
public interface IInteractable
{
    void Interact();
}

// Door class
public class Door : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Door opened!");
    }
}

// Chest class
public class Chest : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Chest opened! Treasure found.");
    }
}

// Abstract shape class
public abstract class Shape
{
    public abstract double GetArea();
}

// Circle class
public class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

// Rectangle class
public class Rectangle : Shape
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

// NPC class
public class NPC : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Interaction with NPC started.");
        Talk();
    }

    public void Talk()
    {
        Console.WriteLine("NPC: Welcome, traveler!");
    }
}

// Independent tasks demonstration
public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: Interactable Objects ===");

        Door door = new Door();
        Chest chest = new Chest();

        door.Interact();
        chest.Interact();

        Console.WriteLine("\n=== Task 2: Shape Areas ===");

        Circle circle = new Circle(5);
        Rectangle rectangle = new Rectangle(8, 4);

        Console.WriteLine($"Circle area: {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");

        Console.WriteLine("\n=== Task 3: Shape Polymorphism ===");

        Shape[] shapes =
        {
            circle,
            rectangle,
            new Circle(3),
            new Rectangle(10, 6)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(
                $"{shape.GetType().Name}: {shape.GetArea():F2}");
        }

        Console.WriteLine("\n=== Task 4: NPC Interaction ===");

        NPC npc = new NPC();
        npc.Interact();

        Console.WriteLine("\n=== Interaction Polymorphism ===");

        IInteractable[] objects = { door, chest, npc };

        foreach (IInteractable obj in objects)
        {
            obj.Interact();
        }
    }
}