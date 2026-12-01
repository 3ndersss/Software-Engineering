using System;
using System.Collections.Generic;

// Car class
public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public double Mileage { get; private set; }

    // Constructor
    public Car(string brand, int year, double mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    // Increase car mileage
    public void Drive(double distance)
    {
        if (distance > 0)
        {
            Mileage += distance;
        }
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Brand: {Brand}, Year: {Year}, Mileage: {Mileage} km");
    }
}

// Book class
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    // Constructor
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // Display book information
    public void DisplayInfo()
    {
        Console.WriteLine(
            $"Title: {Title}, Author: {Author}, Year: {Year}");
    }
}

// Independent tasks demonstration
public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: Car Object ===");

        Car car = new Car("BMW", 2020, 45000);

        car.ShowInfo();

        Console.WriteLine("\n=== Task 2: Driving ===");

        Console.WriteLine("Mileage before: " + car.Mileage);

        car.Drive(250);

        Console.WriteLine("Distance traveled: 250 km");
        Console.WriteLine("Mileage after: " + car.Mileage);

        Console.WriteLine("\n=== Task 3: Multiple Cars ===");

        Car secondCar = new Car("Audi", 2022, 28000);
        secondCar.ShowInfo();

        Console.WriteLine("\n=== Task 4: Book Collection ===");

        List<Book> books = new List<Book>
        {
            new Book("Clean Code", "Robert Martin", 2008),
            new Book("Design Patterns", "Gang of Four", 1994),
            new Book("The Pragmatic Programmer", "Hunt and Thomas", 1999)
        };

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }

        Console.WriteLine("Total books: " + books.Count);
    }
}