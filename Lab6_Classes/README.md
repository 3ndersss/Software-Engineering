# Лабораторна робота №6

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Класи та об’єкти в C#: основи об’єктно-орієнтованого підходу  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Ознайомитися з класами, об’єктами та інкапсуляцією в C#. Навчитися оголошувати поля, властивості, методи й конструктори, створювати екземпляри класів та обробляти колекції об’єктів.

## Середовище розробки

Visual Studio Code, C# Dev Kit, .NET SDK 8.0.428. Робота виконана як консольний застосунок без Unity.

## Теоретичні відомості

Клас визначає структуру та поведінку об’єктів, а об’єкт є конкретним екземпляром класу. Конструктор ініціалізує стан нового об’єкта. Інкапсуляція обмежує безпосередній доступ до внутрішніх даних і надає контрольований доступ через властивості та методи. Властивості `get` і `set` забезпечують читання та присвоєння значень; `private set` дозволяє змінювати значення лише всередині класу.

## Структура проєкту та запуск

- [`Program.cs`](Program.cs) — точка входу.
- [`Lab6_Classes.cs`](Lab6_Classes.cs) — класи Student, Rectangle та демонстрація.
- [`IndependentTasks.cs`](IndependentTasks.cs) — класи Car, Book та самостійні завдання.
- [`Lab6_Classes.csproj`](Lab6_Classes.csproj) — конфігурація проєкту.
- `Screenshots/` — результати виконання.

```powershell
dotnet run
```

## Хід виконання

Створено консольний проєкт `Lab6_Classes`. Для класу Student одразу реалізовано фінальний варіант із приватними полями, конструктором та публічними властивостями. Створено три об’єкти Student та виведено їхні дані через `foreach`. Додатково створено клас Rectangle для розрахунку площі. Самостійна частина містить класи Car і Book, демонстрацію зміни пробігу та перебір колекції книг.

### 1. Основна частина — `Lab6_Classes.cs`

```csharp
using System;
using System.Collections.Generic;

// Клас студента
public class Student
{
    private string name;
    private int age;
    private double grade;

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

    // Ініціалізація полів через конструктор
    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Name: {Name}, Age: {Age}, Grade: {Grade}");
    }
}

// Клас прямокутника
public class Rectangle
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public double CalculateArea()
    {
        return width * height;
    }
}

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
        Console.WriteLine("Rectangle 1: " + rectangle1.CalculateArea());
        Console.WriteLine("Rectangle 2: " + rectangle2.CalculateArea());
        Console.WriteLine("Rectangle 3: " + rectangle3.CalculateArea());
    }
}
```

### 2. Самостійні завдання — `IndependentTasks.cs`

```csharp
using System;
using System.Collections.Generic;

public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public double Mileage { get; private set; }

    public Car(string brand, int year, double mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    // Збільшення пробігу лише на додатну відстань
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

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Console.WriteLine(
            $"Title: {Title}, Author: {Author}, Year: {Year}");
    }
}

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
```

### 3. Точка входу — `Program.cs`

```csharp
Lab6_Classes.Run();
IndependentTasks.Run();
```

## Результати виконання

| Перевірка | Фактичний результат |
|---|---|
| Початковий стан Student | Andrii, 21, 92 |
| Зміна властивості Grade | 92 → 96 |
| Колекція Student | Andrii, Bohdan, Anna |
| Площі прямокутників | 20, 24, 60 |
| Початковий пробіг BMW | 45000 км |
| Відстань поїздки | 250 км |
| Новий пробіг BMW | 45250 км |
| Другий автомобіль | Audi, 2022, 28000 км |
| Колекція Book | 3 книги |

![Результат основної частини](Screenshots/01-main-result.png)

*Рисунок 1 — Створення об’єктів Student, зміна оцінки та обчислення площ прямокутників.*

![Результат самостійних завдань](Screenshots/02-independent-result.png)

*Рисунок 2 — Робота класів Car і Book, зміна пробігу та виведення колекції книг.*

Наведені результати підтверджені скріншотами консольного виконання. Перевірка некоректних вхідних даних (зокрема від’ємних розмірів прямокутника або відстані) окремо не проводилася. Дані об’єктів мають демонстраційний характер.

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Вивід даних студентів, площ прямокутників і зміни пробігу автомобіля. Використано інший набір демонстраційних об’єктів.

![Вивід інформації про об’єкти класів Student, Rectangle та Car.](Screenshots/Unity/03_Lab06_console.png)

*Вивід інформації про об’єкти класів Student, Rectangle та Car.*

## Контрольні запитання

1. **Що таке клас і чим він відрізняється від об’єкта?** Клас є описом структури й поведінки, а об’єкт — конкретним екземпляром класу з власним станом.
2. **Яке призначення конструктора?** Конструктор викликається при створенні об’єкта та ініціалізує його поля або властивості.
3. **Що таке інкапсуляція?** Це приховування внутрішнього стану та надання контрольованого доступу до нього через публічний інтерфейс класу.
4. **Як створити кілька об’єктів одного класу?** Кілька разів викликати конструктор через `new`, наприклад `new Student("Anna", 21, 98)`, та зберегти екземпляри в окремих змінних або колекції.
5. **У чому різниця між полем і властивістю?** Поле зберігає дані, а властивість надає доступ до значення через аксесори `get` і `set` та може містити додаткову логіку.
6. **Як викликати метод для конкретного об’єкта?** Використати ім’я змінної об’єкта, крапку та назву методу, наприклад `student.ShowInfo()`.

## Висновки

У ході лабораторної роботи реалізовано класи Student, Rectangle, Car і Book. Продемонстровано створення екземплярів, ініціалізацію через конструктори, читання та зміну властивостей, виклик методів і перебір колекцій об’єктів. Отримані результати відповідають заданим демонстраційним значенням. Закріплено основи інкапсуляції та об’єктно-орієнтованого підходу в C#.
