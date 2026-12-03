# Лабораторна робота №11

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Патерн Factory Method: створення об’єктів без прив’язки до конкретних класів  
**Виконав:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д.

## Мета роботи

Ознайомитися з патерном Factory Method, реалізувати створення ігрових об’єктів через спільні контракти та продемонструвати розширення фабричної системи без зміни логіки спавнера.

## Середовище та обмеження

Visual Studio Code, C#, .NET SDK 8.0. Роботу адаптовано до консольного застосунку. Unity Editor, префаби, ScriptableObject та графічні кнопки фактично не використовувалися. Реєстр фабрик є консольною альтернативою конфігурації, а клавіатурне меню — альтернативою UI. Зображення Unity нижче є згенерованими концептуальними макетами, а не доказами виконання в Unity.

## Теоретичні відомості

Factory Method — породжувальний патерн, у якому базовий клас визначає фабричний метод, а похідні класи визначають конкретний тип продукту. Клієнт працює з абстракцією продукту. Проста фабрика зі switch централізує створення, проте відрізняється від класичного Factory Method: додавання нового типу зазвичай потребує редагування switch.

## Структура проєкту

- `Scripts/Patterns/EnemyFactory.cs` — контракт IEnemy, продукти, фабрики та реєстр EnemySpawner.
- `Scripts/Patterns/WeaponFactory.cs` — контракт IWeapon, три види зброї та проста фабрика.
- `Lab11_Factory.cs` — сценарій демонстрації та інтерактивне меню.
- `Program.cs` — точка входу.
- `Results/console.txt` — фактичний текстовий вивід, наданий після запуску.
- `Illustrations/` — згенеровані концептуальні макети.

## Хід виконання

### 1. Контракт і продукти

Створено інтерфейс `IEnemy` з методом `Attack()`. Класи Goblin, Troll і Orc реалізують різні повідомлення про атаку.

```csharp
public interface IEnemy
{
    void Attack();
}
public abstract class EnemyFactory
{
    public abstract IEnemy CreateEnemy();
}
public class GoblinFactory : EnemyFactory
{
    public override IEnemy CreateEnemy() => new Goblin();
}
```

### 2. Реєстрація і створення ворогів

Спавнер зберігає словник фабрик. Розширення виконується реєстрацією нового об’єкта фабрики, а не зміною алгоритму пошуку.

```csharp
public class EnemySpawner
{
    private readonly Dictionary<string, EnemyFactory> factories =
        new(StringComparer.OrdinalIgnoreCase);

    public void Register(string type, EnemyFactory factory)
    {
        factories[type] = factory;
    }

    public IEnemy CreateEnemy(string type)
    {
        if (factories.TryGetValue(type, out var factory))
        {
            Console.WriteLine("Enemy spawned: " + type);
            return factory.CreateEnemy();
        }
        throw new ArgumentException("Unknown enemy: " + type);
    }
}
```

```csharp
EnemySpawner spawner = new EnemySpawner();
spawner.Register("Goblin", new GoblinFactory());
spawner.Register("Troll", new TrollFactory());
IEnemy goblin = spawner.CreateEnemy("Goblin");
goblin.Attack();
spawner.Register("Orc", new OrcFactory());
spawner.CreateEnemy("Orc").Attack();
```

Новий тип потребує власної реалізації IEnemy, конкретної фабрики та реєстрації. Код EnemySpawner не змінюється. Невідомий тип Dragon викликає ArgumentException, яку оброблено у демонстрації.

### 3. UML-діаграма фабрики ворогів

```mermaid
classDiagram
    class IEnemy {
        <<interface>>
        +Attack()
    }
    class EnemyFactory {
        <<abstract>>
        +CreateEnemy() IEnemy
    }
    class EnemySpawner {
        +Register(type, factory)
        +CreateEnemy(type) IEnemy
    }
    EnemySpawner --> EnemyFactory : registry
    EnemyFactory <|-- GoblinFactory
    EnemyFactory <|-- TrollFactory
    EnemyFactory <|-- OrcFactory
    IEnemy <|.. Goblin
    IEnemy <|.. Troll
    IEnemy <|.. Orc
    GoblinFactory ..> Goblin : creates
    TrollFactory ..> Troll : creates
    OrcFactory ..> Orc : creates
```

### 4. Самостійна робота: WeaponFactory

Визначено контракт IWeapon із методами Attack() та ShowInfo(). Меч, лук та магічна куля мають різні демонстраційні характеристики. Для зброї використано просту фабрику зі switch, відповідно до підходу в методичці.

```csharp
public interface IWeapon
{
    void Attack();
    void ShowInfo();
}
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
```

```mermaid
classDiagram
    class IWeapon {
        <<interface>>
        +Attack()
        +ShowInfo()
    }
    class WeaponFactory {
        +CreateWeapon(type) IWeapon
    }
    IWeapon <|.. Sword
    IWeapon <|.. Bow
    IWeapon <|.. MagicBall
    WeaponFactory ..> Sword : creates
    WeaponFactory ..> Bow : creates
    WeaponFactory ..> MagicBall : creates
```

| Тип | Шкода | Дальність | Ефект |
|---|---:|---:|---|
| Sword | 35 | 2 м | Melee attack |
| Bow | 25 | 30 м | Ranged attack |
| Magic Ball | 50 | 20 м | Magic explosion |

Вибір реалізовано через Console.ReadLine(): 1 — меч, 2 — лук, 3 — магічна куля, 0 — вихід. Обраний тип передається у фабрику, а клієнт викликає спільні методи IWeapon. Значення шкоди та дальності — навчальні, фізична симуляція атаки відсутня.

## Результати виконання

| Перевірка | Фактичний результат |
|---|---|
| Створення Goblin | Damage: 15 |
| Створення Troll | Damage: 40 |
| Реєстрація Orc | Damage: 30 |
| Невідомий тип Dragon | Error handled: Unknown enemy: Dragon |
| Вибір 1 | Sword, Damage: 35 |
| Вибір 2 | Bow, Damage: 25 |
| Вибір 3 | Magic Ball, Damage: 50 |
| Вибір 0 | Factory demonstration completed. |

Повний фактичний текстовий вивід: [console.txt](Results/console.txt). Окреме тестування неправильних пунктів меню не підтверджено наданим виводом.

## Концептуальні ілюстрації Unity

Наведені макети створено генеративним ШІ для візуалізації можливої реалізації. Вони не є скріншотами реального запуску, а зображені елементи редактора, сцени, префаби та журнали не підтверджують існування Unity-проєкту.

![Згенерований макет спавну ворогів](Illustrations/enemy_mock.png)

*Рисунок 1 — Концепція інтерфейсу спавнера ворогів (згенерований макет).* 

![Згенерований макет вибору зброї](Illustrations/weapon_mock.png)

*Рисунок 2 — Концепція інтерфейсу вибору зброї (згенерований макет).* 

## Контрольні запитання

1. **У чому полягає ідея Factory Method?** Визначити спільний фабричний метод створення продукту, делегувавши вибір конкретного типу похідним фабрикам.
2. **Чим фабрика відрізняється від прямого new?** Клієнт не створює конкретний продукт самостійно, а отримує його через фабрику. Залежність від деталей створення локалізується.
3. **Які проблеми вирішує патерн?** Зменшує жорсткі залежності від конкретних класів, дублювання логіки створення та спрощує розширення системи.
4. **Як реалізувати у Unity через префаби?** Фабрика може отримувати посилання на префаб із конфігурації та створювати екземпляр через Instantiate(). У цій роботі такий підхід розглянуто теоретично.
5. **Які переваги у підтримуваності?** Код створення зосереджено у фабриках; клієнти працюють через контракт, а нові продукти можна підключати без редагування алгоритму спавнера.

## Запуск

```powershell
dotnet run
```

## Висновки

Реалізовано Factory Method для створення ворогів і просту фабрику для створення зброї. Продемонстровано поліморфні виклики, реєстрацію нового типу без зміни логіки спавнера, обробку невідомого типу та інтерактивний вибір зброї. Результати консольного виконання підтверджують роботу програмної логіки. Вимоги, специфічні для Unity, залишаються нереалізованими у фактичному середовищі; їх представлено лише концептуальними ілюстраціями.
