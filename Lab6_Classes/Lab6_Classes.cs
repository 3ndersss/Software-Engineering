using System;
using System.Collections.Generic;

// Student class
public class Student
{
    // Private fields
    private string name;
    private int age;
    private double grade;

    // Public properties
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    // Constructor
    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    // Display student information
    public void ShowInfo()
    {
        Console.WriteLine(
            $"Name: {Name}, Age: {Age}, Grade: {Grade}");
    }
}

// Rectangle class
public class Rectangle
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    // Calculate rectangle area
    public double CalculateArea()
    {
        return width * height;
    }
}

// Main demonstration
public class Lab6_Classes
{
    public static void Run()
    {
        Console.WriteLine("=== Student Object ===");

        Student student = new Student("Andrii", 21, 92);

        student.ShowInfo();

        Console.WriteLine("\n=== Encapsulation ===");

        Console.WriteLine("Grade before: " + student.Grade);

        student.Grade = 96;

        Console.WriteLine("Grade after: " + student.Grade);

        Console.WriteLine("\n=== Multiple Objects ===");

        List<Student> students = new List<Student>
        {
            student,
            new Student("Bohdan", 20, 85),
            new Student("Anna", 21, 98)
        };

        foreach (Student s in students)
        {
            s.ShowInfo();
        }

        Console.WriteLine("\n=== Rectangle Area ===");

        Rectangle rectangle1 = new Rectangle(5, 4);
        Rectangle rectangle2 = new Rectangle(8, 3);
        Rectangle rectangle3 = new Rectangle(10, 6);

        Console.WriteLine("Rectangle 1: " +
                          rectangle1.CalculateArea());

        Console.WriteLine("Rectangle 2: " +
                          rectangle2.CalculateArea());

        Console.WriteLine("Rectangle 3: " +
                          rectangle3.CalculateArea());
    }
}