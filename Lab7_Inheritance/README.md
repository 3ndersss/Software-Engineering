# Лабораторна робота №7

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Наслідування та поліморфізм у C#: повторне використання та розширення коду  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Ознайомитися з принципами наслідування та поліморфізму в C#. Навчитися створювати базові та похідні класи, перевизначати методи, використовувати ключові слова `virtual`, `override` та `base` для повторного використання й розширення коду.

## Середовище розробки

Visual Studio Code, C# Dev Kit, .NET SDK 8.0.428. Консольний застосунок без Unity.

## Теоретичні відомості

Наслідування дозволяє похідному класу використовувати спільні члени базового класу та додавати власну функціональність. Поліморфізм дає змогу викликати один віртуальний метод через посилання базового типу, отримуючи поведінку фактичного типу об’єкта під час виконання. Модифікатор `protected` забезпечує доступ до членів у класі та його нащадках. `virtual` дозволяє перевизначення, `override` реалізує його, а `base` використовується для виклику конструктора або методу базового класу.

## Структура проєкту та запуск

- [`Lab7_Inheritance.cs`](Lab7_Inheritance.cs) — ієрархія персонажів та демонстрація.
- [`IndependentTasks.cs`](IndependentTasks.cs) — ієрархія транспортних засобів.
- [`Program.cs`](Program.cs) — виклик обох частин.
- [`Lab7_Inheritance.csproj`](Lab7_Inheritance.csproj) — конфігурація проєкту.
- [`Results/console-output.txt`](Results/console-output.txt) — наданий текстовий результат виконання.
- `Screenshots/` — скріншот основної частини.

```powershell
dotnet run
```

## Хід виконання

1. Створено базовий клас `Character` з полями `name`, `health` та віртуальними методами `ShowInfo()` і `Action()`.
2. Створено похідні класи `Warrior` та `Mage`, які містять власні характеристики й методи `Attack()` та `CastSpell()`.
3. Перевизначено `Action()` у похідних класах. Через посилання `Character` викликано метод фактичного об’єкта `Warrior`.
4. Використано `base.ShowInfo()` для відображення спільних даних і `base(name, health)` для ініціалізації базових полів.
5. Створено масив `Character[]` та виконано поліморфні виклики в циклі `foreach`.
6. У поглибленому завданні створено клас `Healer` з полем `healingPower`, методом `Heal()` і перевизначенням `Action()`.

### UML-діаграма ієрархії персонажів

```mermaid
classDiagram
    Character <|-- Warrior
    Character <|-- Mage
    Character <|-- Healer
    class Character {
        #string name
        #int health
        +ShowInfo() void
        +Action() void
    }
    class Warrior {
        -int strength
        +Attack() void
        +ShowInfo() void
        +Action() void
    }
    class Mage {
        -int mana
        +CastSpell() void
        +ShowInfo() void
        +Action() void
    }
    class Healer {
        -int healingPower
        +Heal() void
        +ShowInfo() void
        +Action() void
    }
```

### Код основної частини — `Lab7_Inheritance.cs`

```csharp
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
```

## Самостійна робота

Створено базовий клас `Vehicle` та похідні класи `Car`, `Bicycle`. Кожен похідний клас перевизначає `Move()` та спочатку викликає `base.Move()` для виконання спільної логіки. Клас `Car` має властивість `EnginePower`, а `Bicycle` — `NumberOfGears`. Створено масив з чотирьох об’єктів типу `Vehicle` та виконано перебір через `foreach`.

### UML-діаграма транспортних засобів

```mermaid
classDiagram
    Vehicle <|-- Car
    Vehicle <|-- Bicycle
    class Vehicle {
        +string Name
        +Move() void
    }
    class Car {
        +int EnginePower
        +Move() void
    }
    class Bicycle {
        +int NumberOfGears
        +Move() void
    }
```

### Код самостійної роботи — `IndependentTasks.cs`

```csharp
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
        Console.WriteLine($"Car {Name} drives on the road.");
        Console.WriteLine($"Engine power: {EnginePower} HP");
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
        Console.WriteLine($"Bicycle {Name} moves using pedals.");
        Console.WriteLine($"Number of gears: {NumberOfGears}");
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
```

### Точка входу — `Program.cs`

```csharp
Lab7_Inheritance.Run();
IndependentTasks.Run();
```

## Результати виконання

![Результати основної частини](Screenshots/01-main-result.png)

*Рисунок 1 — Консольний вивід демонстрації наслідування та поліморфізму персонажів (наданий скріншот).*

| Перевірка | Фактичний результат |
|---|---|
| Warrior | Arthur: здоров’я 150, сила 40 |
| Mage | Merlin: здоров’я 80, мана 120 |
| Healer | Luna: здоров’я 100, сила лікування 35 |
| Посилання базового типу | Викликано Action() класу Warrior |
| Масив Character[] | Викликано власні реалізації методів трьох типів |
| Car | BMW — 250 HP; Audi — 190 HP |
| Bicycle | Giant — 21 передача; Trek — 24 передачі |
| Масив Vehicle[] | 4 об’єкти, спільна та спеціалізована поведінка |

### Повний текстовий результат

Нижче наведено консольний вивід, наданий після виконання обох частин. Для самостійної частини використано текстовий результат, а не скріншот.

```text
=== Warrior Object ===
Name: Arthur, Health: 150
Strength: 40
Arthur attacks! Strength: 40

=== Mage Object ===
Name: Merlin, Health: 80
Mana: 120
Merlin casts a spell! Mana: 120

=== Base Class Reference ===
Arthur attacks! Strength: 40

=== Polymorphism ===
Arthur attacks! Strength: 40
Merlin casts a spell! Mana: 120

=== Additional Task: Healer ===
Name: Luna, Health: 100
Healing power: 35
Luna: Healing ally... Power: 35

=== All Characters ===
Name: Arthur, Health: 150
Strength: 40
Arthur attacks! Strength: 40

Name: Merlin, Health: 80
Mana: 120
Merlin casts a spell! Mana: 120

Name: Luna, Health: 100
Healing power: 35
Luna: Healing ally... Power: 35


=== Task 1: Vehicle Objects ===
BMW starts moving.
Car BMW drives on the road.
Engine power: 250 HP

Giant starts moving.
Bicycle Giant moves using pedals.
Number of gears: 21

=== Task 2: Vehicle Polymorphism ===
BMW starts moving.
Car BMW drives on the road.
Engine power: 250 HP

Giant starts moving.
Bicycle Giant moves using pedals.
Number of gears: 21

Audi starts moving.
Car Audi drives on the road.
Engine power: 190 HP

Trek starts moving.
Bicycle Trek moves using pedals.
Number of gears: 24

Total vehicles: 4
```

Перевірено відповідність результатів демонстраційним даним та очікуваним викликам методів. Окреме тестування некоректних параметрів не проводилося. Методи атаки, заклинання й лікування демонструють поведінку через повідомлення, а не зміну здоров’я чи мани.

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Вивід дій персонажів та транспортних засобів для демонстрації наслідування й поліморфізму. Окремі характеристики та повідомлення відрізняються від консольного проєкту.

![Повідомлення про дії персонажів і транспортних засобів.](Screenshots/Unity/02_Lab07_console.png)

*Повідомлення про дії персонажів і транспортних засобів.*

## Контрольні запитання

1. **Що таке наслідування і які його переваги?** Наслідування — створення похідного класу на основі базового. Воно сприяє повторному використанню коду, розширенню поведінки та зменшенню дублювання.
2. **Для чого використовується `virtual`?** Позначає метод або інший відповідний член, який може бути перевизначено в похідному класі.
3. **Як відрізняються `override` і `new`?** `override` перевизначає віртуальний метод, а виклик залежить від фактичного типу об’єкта. `new` приховує успадкований член; вибір прихованого методу залежить від статичного типу посилання.
4. **Що таке поліморфізм і як він проявляється у C#?** Це можливість працювати з різними типами через спільний базовий тип або інтерфейс. Наприклад, `Character[]` містить різні похідні об’єкти, для яких `Action()` виконується по-різному.
5. **Навіщо використовувати `base`?** Для звернення до реалізації базового класу, зокрема виклику його конструктора або методу, щоб повторно використовувати спільну логіку.
6. **Чи можна створювати об’єкт базового класу для похідного?** Посиланню базового типу можна присвоїти об’єкт похідного класу (`Character c = new Warrior("Arthur", 150, 40);`). Об’єкт самого базового класу не стає похідним і не може бути безпечно присвоєний змінній похідного типу лише шляхом приведення. Неабстрактний базовий клас можна створювати окремо.

## Висновки

У ході лабораторної роботи реалізовано дві ієрархії класів, застосовано наслідування, перевизначення методів і поліморфізм. Використано `virtual`, `override` та `base`, створено масиви базових типів та продемонстровано виклики спеціалізованої поведінки через спільний інтерфейс базового класу. Отримані результати підтверджують правильність роботи розглянутих механізмів на демонстраційних даних.
