# Лабораторна робота №8

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Інтерфейси та абстрактні класи в C#: узагальнення поведінки об’єктів  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Ознайомитися з інтерфейсами та абстрактними класами у C#, навчитися визначати спільні контракти, реалізовувати їх у різних класах і застосовувати поліморфізм для повторного використання коду.

## Середовище розробки

Visual Studio Code, C# Dev Kit, .NET SDK 8.0.428. Консольний застосунок без Unity.

## Теоретичні відомості

Інтерфейс визначає контракт поведінки, який реалізують класи. Абстрактний клас не можна створити безпосередньо; він може містити поля, конструктори, реалізовані та абстрактні методи. Конкретні похідні класи реалізують абстрактні методи з модифікатором `override`. Клас може реалізовувати декілька інтерфейсів, але наслідувати лише один базовий клас. Поліморфізм дозволяє виконувати різні реалізації через один спільний тип.

## Структура проєкту та запуск

- [Lab8_Interfaces.cs](Lab8_Interfaces.cs) — основна частина.
- [IndependentTasks.cs](IndependentTasks.cs) — самостійні завдання.
- [Program.cs](Program.cs) — точка входу.
- [Lab8_Interfaces.csproj](Lab8_Interfaces.csproj) — конфігурація .NET.
- [Results/console-output.txt](Results/console-output.txt) — текстовий результат, наданий після запуску.
- `Screenshots/` — скріншот основної частини.

```powershell
dotnet run
```

## Хід виконання

1. Оголошено інтерфейс `IDamageable` із методом `TakeDamage(int amount)`.
2. Створено класи `Enemy`, `Player` та `Boss`, що реалізують контракт із різними повідомленнями.
3. Через список `List<IDamageable>` здійснено поліморфні виклики з параметром 30.
4. Створено абстрактний клас `Weapon` із полем `name`, абстрактним методом `Attack()` та реалізованим методом `ShowInfo()`.
5. У класах `Sword` та `Bow` перевизначено `Attack()`; продемонстровано виклики через масив `Weapon[]`.
6. У поглибленому завданні клас `Character` реалізує `IMovable` та `IAttackable` одночасно; обидва методи викликано через відповідні інтерфейсні посилання.

### UML: інтерфейс IDamageable

```mermaid
classDiagram
    class IDamageable {
        <<interface>>
        +TakeDamage(int amount) void
    }
    IDamageable <|.. Enemy
    IDamageable <|.. Player
    IDamageable <|.. Boss
    class Enemy {
        +TakeDamage(int amount) void
    }
    class Player {
        +TakeDamage(int amount) void
    }
    class Boss {
        +TakeDamage(int amount) void
    }
```

### UML: абстрактний клас Weapon

```mermaid
classDiagram
    class Weapon {
        <<abstract>>
        #string name
        +Attack()* void
        +ShowInfo() void
    }
    Weapon <|-- Sword
    Weapon <|-- Bow
    class Sword {
        +Attack() void
    }
    class Bow {
        +Attack() void
    }
```

### UML: декілька інтерфейсів

```mermaid
classDiagram
    class IMovable {
        <<interface>>
        +Move() void
    }
    class IAttackable {
        <<interface>>
        +Attack() void
    }
    IMovable <|.. Character
    IAttackable <|.. Character
    class Character {
        +Move() void
        +Attack() void
    }
```

### Код основної частини (`Lab8_Interfaces.cs`)

```csharp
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

public class Sword : Weapon
{
    public Sword() : base("Steel Sword") { }

    public override void Attack()
    {
        Console.WriteLine("Swing sword!");
    }
}

public class Bow : Weapon
{
    public Bow() : base("Longbow") { }

    public override void Attack()
    {
        Console.WriteLine("Shoot arrow!");
    }
}

public interface IMovable
{
    void Move();
}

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
            player, enemy, boss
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
```

## Самостійна робота

1. Створено контракт `IInteractable` та реалізації `Door`, `Chest`.
2. Створено абстрактний клас `Shape` і реалізації `Circle`, `Rectangle`. Площа кола обчислюється за формулою S = πr², площа прямокутника — S = width × height.
3. Через масив `Shape[]` виконано обчислення площ чотирьох об’єктів.
4. Клас `NPC` реалізує `IInteractable`; метод `Interact()` викликає власний метод `Talk()`. Додатково продемонстровано поліморфний перебір дверей, скрині та NPC.

### UML: інтерфейс IInteractable

```mermaid
classDiagram
    class IInteractable {
        <<interface>>
        +Interact() void
    }
    IInteractable <|.. Door
    IInteractable <|.. Chest
    IInteractable <|.. NPC
    class Door {
        +Interact() void
    }
    class Chest {
        +Interact() void
    }
    class NPC {
        +Interact() void
        +Talk() void
    }
```

### UML: абстрактний клас Shape

```mermaid
classDiagram
    class Shape {
        <<abstract>>
        +GetArea()* double
    }
    Shape <|-- Circle
    Shape <|-- Rectangle
    class Circle {
        -double radius
        +GetArea() double
    }
    class Rectangle {
        -double width
        -double height
        +GetArea() double
    }
```

### Код самостійної роботи (`IndependentTasks.cs`)

```csharp
using System;

public interface IInteractable
{
    void Interact();
}

public class Door : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Door opened!");
    }
}

public class Chest : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Chest opened! Treasure found.");
    }
}

public abstract class Shape
{
    public abstract double GetArea();
}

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
        Shape[] shapes = { circle, rectangle, new Circle(3), new Rectangle(10, 6) };
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name}: {shape.GetArea():F2}");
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
```

### Точка входу (`Program.cs`)

```csharp
Lab8_Interfaces.Run();
IndependentTasks.Run();
```

## Результати виконання

![Результат основної частини](Screenshots/01-main-result.png)

*Рисунок 1 — фактичний скріншот виконання основної частини.*

Повний текстовий результат запуску (наданий користувачем):

```text
=== Interface Implementation ===
Enemy took 25 damage!
Player lost 15 HP!
Boss took 50 damage!
Boss enraged!

=== Interface Polymorphism ===
Player lost 30 HP!
Enemy took 30 damage!
Boss took 30 damage!
Boss enraged!

=== Abstract Class ===
Weapon: Steel Sword
Swing sword!
Weapon: Longbow
Shoot arrow!

=== Weapon Polymorphism ===
Weapon: Steel Sword
Swing sword!
Weapon: Longbow
Shoot arrow!

=== Multiple Interfaces ===
Character is moving.
Character attacks the enemy!

=== Task 1: Interactable Objects ===
Door opened!
Chest opened! Treasure found.

=== Task 2: Shape Areas ===
Circle area: 78,54
Rectangle area: 32,00

=== Task 3: Shape Polymorphism ===
Circle: 78,54
Rectangle: 32,00
Circle: 28,27
Rectangle: 60,00

=== Task 4: NPC Interaction ===
Interaction with NPC started.
NPC: Welcome, traveler!

=== Interaction Polymorphism ===
Door opened!
Chest opened! Treasure found.
Interaction with NPC started.
NPC: Welcome, traveler!
```

| Перевірка | Отриманий результат |
|---|---|
| IDamageable | Три різні реалізації, у спільному циклі параметр 30 |
| Weapon | Swing sword! / Shoot arrow! |
| Character | Move() та Attack() виконано |
| IInteractable | Різні повідомлення Door, Chest та NPC |
| Circle (r = 5) | 78,54 |
| Rectangle (8 × 4) | 32,00 |
| Circle (r = 3) | 28,27 |
| Rectangle (10 × 6) | 60,00 |
| NPC | Взаємодія та привітання |

Методи отримання шкоди демонструють повідомлення, а не зміну стану здоров’я. Площі форматуються до двох десяткових знаків. Перевірено наведені сценарії; окремого тестування некоректних розмірів або від’ємної шкоди не проводилося. Скріншот самостійної частини не надано, тому її результат представлено текстом.

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Вивід різних реалізацій методів отримання шкоди, атаки та переміщення. Значення шкоди й повідомлення відрізняються від консольної реалізації.

![Вивід реалізацій інтерфейсів і методів похідних класів.](Screenshots/Unity/06_Lab08_console.png)

*Вивід реалізацій інтерфейсів і методів похідних класів.*

## Контрольні запитання

1. **Чим інтерфейс відрізняється від абстрактного класу?** Інтерфейс задає контракт; абстрактний клас також може зберігати стан, мати конструктори та спільну реалізацію. У сучасному C# інтерфейси можуть містити реалізації за замовчуванням, але не мають звичайних полів екземпляра.
2. **Чому інтерфейси називають контрактами?** Вони визначають доступні операції та вимоги до реалізацій, завдяки чому клієнтський код може працювати через спільний тип.
3. **Чи може клас реалізовувати кілька інтерфейсів?** Так, їх перелічують через кому після двокрапки. Приклад: `Character : IMovable, IAttackable`.
4. **У чому перевага абстрактного класу над звичайним?** Він дає змогу заборонити безпосереднє створення екземплярів і вимагати від конкретних нащадків реалізації абстрактних методів, зберігаючи спільний код.
5. **Що означає abstract?** Для класу — неможливість безпосереднього створення екземпляра; для методу класу — відсутність реалізації та необхідність перевизначення у конкретному похідному класі.
6. **Як інтерфейси та абстрактні класи реалізують поліморфізм?** Через посилання спільного типу можна викликати методи різних фактичних типів об’єктів. У роботі це показано на `List<IDamageable>`, `Weapon[]`, `Shape[]` та `IInteractable[]`.

## Висновки

У ході роботи розглянуто механізми інтерфейсів та абстрактних класів у C#. Реалізовано спільні контракти для різних об’єктів, наслідування абстрактних класів та перевизначення методів. Продемонстровано поліморфні виклики через масиви й списки спільних типів. Отримані результати підтверджують коректність демонстраційних сценаріїв та можливість розширення програми без дублювання спільної логіки.
