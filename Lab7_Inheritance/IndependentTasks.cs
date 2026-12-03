using System;

// Base class Vehicle
public class Vehicle
{
    public string Name { get; set; }

    public Vehicle(string name)
    {
        Name = name;
    }

    public virtual void Move()
    {
        Console.WriteLine($"{Name} starts moving.");
    }
}

// Derived class Car
public class Car : Vehicle
{
    public int EnginePower { get; set; }

    public Car(string name, int enginePower)
        : base(name)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move();

        Console.WriteLine(
            $"Car {Name} drives on the road.");

        Console.WriteLine(
            $"Engine power: {EnginePower} HP");
    }
}

// Derived class Bicycle
public class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(string name, int numberOfGears)
        : base(name)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move();

        Console.WriteLine(
            $"Bicycle {Name} moves using pedals.");

        Console.WriteLine(
            $"Number of gears: {NumberOfGears}");
    }
}

// Independent tasks demonstration
public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: Vehicle Objects ===");

        Car car = new Car("BMW", 250);
        Bicycle bicycle = new Bicycle("Giant", 21);

        car.Move();

        Console.WriteLine();

        bicycle.Move();

        Console.WriteLine("\n=== Task 2: Vehicle Polymorphism ===");

        Vehicle[] vehicles =
        {
            car,
            bicycle,
            new Car("Audi", 190),
            new Bicycle("Trek", 24)
        };

        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.Move();
            Console.WriteLine();
        }

        Console.WriteLine("Total vehicles: " + vehicles.Length);
    }
}