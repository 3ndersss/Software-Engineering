# Лабораторна робота №9

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Шаблони проєктування: введення у патерни, приклади з ігор  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Ознайомитися з класифікацією шаблонів проєктування, реалізувати Singleton та Observer у C#, порівняти прямі залежності з взаємодією через контракт і продемонструвати застосування патернів у моделях ігрових систем.

## Середовище та запуск

Visual Studio Code, C# Dev Kit, .NET 8.0. Використано консольний застосунок замість Unity, як дозволено завданням. Усі ігрові дії, UI та відтворення музики моделюються текстовими повідомленнями; реальний ігровий рушій та аудіо не залучено.

```powershell
cd Lab9_Patterns
dotnet run
```

## Теоретичні відомості

Патерн — типове рішення повторюваної задачі проєктування, а не готовий код. Конкретна реалізація залежить від мови, вимог і контексту системи.

| Група | Призначення | Приклади | Приклад застосування |
|---|---|---|---|
| Породжувальні | Створення об'єктів | Singleton, Factory, Builder | Ігровий GameManager, створення ворогів, формування запитів вебсервісу |
| Структурні | Організація зв'язків об'єктів | Adapter, Composite, Decorator | Адаптер стороннього API у вебсервісі, дерево елементів інтерфейсу мобільного додатка |
| Поведінкові | Організація взаємодії | Observer, State, Strategy, Command | Оновлення ігрового UI, зміна стану персонажа, сповіщення мобільного додатка |

## Структура проєкту

- [Scripts/Patterns/GameManager.cs](Scripts/Patterns/GameManager.cs)
- [Scripts/Patterns/EventManager.cs](Scripts/Patterns/EventManager.cs)
- [Scripts/Patterns/DirectInteraction.cs](Scripts/Patterns/DirectInteraction.cs)
- [Lab9_Patterns.cs](Lab9_Patterns.cs)
- [Scripts/Patterns/AudioManager.cs](Scripts/Patterns/AudioManager.cs)
- [Scripts/Patterns/AchievementSystem.cs](Scripts/Patterns/AchievementSystem.cs)
- [IndependentTasks.cs](IndependentTasks.cs)
- [Program.cs](Program.cs)
- [Текстовий результат запуску](Results/console-output.txt)
- [Скріншот основної частини](Screenshots/01-main-result.png)

## Хід роботи

### 1. Singleton: GameManager

Створено клас із приватним конструктором, статичним екземпляром та властивістю `Instance`. Компоненти CoinCollector та EnemyReward додають 10 і 50 балів до спільного рахунку. Перевірка `ReferenceEquals` підтверджує ідентичність посилань. Статична ініціалізація усуває необхідність ручної перевірки на null; це не означає, що всі операції над рахунком автоматично потокобезпечні.

```mermaid
classDiagram
class GameManager {
  -GameManager instance$
  +GameManager Instance$
  +int Score
  -GameManager()
  +AddScore(int value)
  +ShowScore()
}
class CoinCollector {
  +CollectCoin()
}
class EnemyReward {
  +DefeatEnemy()
}
CoinCollector ..> GameManager : Instance
EnemyReward ..> GameManager : Instance
```

### 2. Observer: EventManager

Інтерфейс ISubscriber визначає метод `UpdateUI(string message)`. EventManager зберігає список підписників, виконує підписку, відписку та розсилку повідомлень. Inventory передає подію підбирання предмета до EventManager, а GameUI та GameLogger реагують незалежно.

```mermaid
classDiagram
class ISubscriber {
  <<interface>>
  +UpdateUI(string message)
}
class EventManager {
  -List~ISubscriber~ subscribers
  +Subscribe(ISubscriber subscriber)
  +Unsubscribe(ISubscriber subscriber)
  +Notify(string message)
}
class Inventory {
  +PickUpItem(string item)
}
class GameUI {
  +UpdateUI(string message)
}
class GameLogger {
  +UpdateUI(string message)
}
Inventory --> EventManager
EventManager --> "0..*" ISubscriber : notifies
ISubscriber <|.. GameUI
ISubscriber <|.. GameLogger
```

### 3. Порівняння прямої взаємодії та Observer

DirectInteraction створює GameUI і GameLogger та викликає їх безпосередньо. Для нового отримувача повідомлень потрібно змінювати цей клас. У Observer достатньо додати реалізацію ISubscriber і зареєструвати її.

| Критерій | Пряма взаємодія | Observer |
|---|---|---|
| Залежності | Конкретні класи | Інтерфейс підписника |
| Додавання отримувача | Зміна DirectInteraction | Реєстрація через Subscribe |
| Видалення отримувача | Зміна логіки викликів | Unsubscribe |
| Простота | Менше класів для малого прикладу | Зручніше при змінній кількості підписників |

### 4. Поглиблене завдання: події інвентарю

Підбирання Health Potion і Magic Sword викликає сповіщення UI і журналу. Після відписки UI повідомлення про Shield надходить лише Logger. Повторна підписка додає UI в кінець списку, тому для Treasure Chest спочатку виводиться LOG, потім UI.

```mermaid
sequenceDiagram
participant I as Inventory
participant E as EventManager
participant U as GameUI
participant L as GameLogger
I->>E: Notify(Health Potion)
E->>U: UpdateUI(message)
E->>L: UpdateUI(message)
```

## Самостійна робота

### 1. Singleton: AudioManager

Єдиний менеджер зберігає поточний трек і гучність. Через одне посилання встановлено Main Theme та 75%, через інше прочитано ті самі налаштування. Math.Clamp обмежує гучність діапазоном 0–100. Звук не відтворюється: це консольна модель.

### 2. Observer: AchievementSystem

Підписники AchievementUI та AchievementLogger отримують повідомлення про відкриття досягнень. HashSet запобігає повторній реєстрації однакової назви. Після відписки UI досягнення Master Warrior надходить лише журналу.

```mermaid
classDiagram
class IAchievementObserver {
  <<interface>>
  +OnAchievementUnlocked(string achievement)
}
class AchievementSystem {
  -List~IAchievementObserver~ observers
  -HashSet~string~ unlocked
  +Subscribe(IAchievementObserver observer)
  +Unsubscribe(IAchievementObserver observer)
  +UnlockAchievement(string achievement)
}
class AchievementUI {
  +OnAchievementUnlocked(string achievement)
}
class AchievementLogger {
  +OnAchievementUnlocked(string achievement)
}
AchievementSystem --> "0..*" IAchievementObserver : notifies
IAchievementObserver <|.. AchievementUI
IAchievementObserver <|.. AchievementLogger
```

### 3. Три корисні шаблони для ігрових систем

- **Singleton:** єдиний екземпляр менеджера для централізованого доступу до спільного стану, наприклад налаштувань звуку. Надмірне застосування може створювати приховані глобальні залежності.
- **Observer:** повідомлення зацікавлених компонентів про події, наприклад оновлення UI після підбирання предмета чи отримання досягнення.
- **Factory:** інкапсуляція логіки створення ворогів та інших об'єктів, щоб клієнтський код не залежав від деталей конструювання конкретних типів. У цій роботі Factory описано теоретично, без окремої реалізації.

## Код програми

Нижче наведено код реалізації з попередніх кроків; форматування місцями скорочено без зміни логіки.

### `Scripts/Patterns/GameManager.cs`

```csharp
using System;

// Singleton pattern
public sealed class GameManager
{
    private static readonly GameManager instance = new GameManager();
    public static GameManager Instance { get { return instance; } }
    public int Score { get; private set; }

    private GameManager() { Score = 0; }

    public void AddScore(int value) { Score += value; }
    public void ShowScore() { Console.WriteLine("Current score: " + Score); }
}

public class CoinCollector
{
    public void CollectCoin()
    {
        GameManager.Instance.AddScore(10);
        Console.WriteLine("Coin collected: +10 points");
    }
}

public class EnemyReward
{
    public void DefeatEnemy()
    {
        GameManager.Instance.AddScore(50);
        Console.WriteLine("Enemy defeated: +50 points");
    }
}
```

### `Scripts/Patterns/EventManager.cs`

```csharp
using System;
using System.Collections.Generic;

public interface ISubscriber
{
    void UpdateUI(string message);
}

// Event publisher
public class EventManager
{
    private readonly List<ISubscriber> subscribers = new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        if (!subscribers.Contains(subscriber)) subscribers.Add(subscriber);
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        subscribers.Remove(subscriber);
    }

    public void Notify(string message)
    {
        foreach (ISubscriber subscriber in subscribers)
            subscriber.UpdateUI(message);
    }
}

public class GameUI : ISubscriber
{
    public void UpdateUI(string message) { Console.WriteLine("[UI] " + message); }
}

public class GameLogger : ISubscriber
{
    public void UpdateUI(string message) { Console.WriteLine("[LOG] " + message); }
}

public class Inventory
{
    private readonly EventManager eventManager;
    public Inventory(EventManager eventManager) { this.eventManager = eventManager; }

    public void PickUpItem(string item)
    {
        eventManager.Notify("Player picked up: " + item);
    }
}
```

### `Scripts/Patterns/DirectInteraction.cs`

```csharp
using System;

// Example without Observer
public class DirectInteraction
{
    private readonly GameUI ui = new GameUI();
    private readonly GameLogger logger = new GameLogger();

    public void PickUpItem(string item)
    {
        string message = "Player picked up: " + item;
        ui.UpdateUI(message);
        logger.UpdateUI(message);
    }
}
```

### `Lab9_Patterns.cs`

```csharp
using System;

public class Lab9_Patterns
{
    public static void Run()
    {
        Console.WriteLine("=== Singleton Pattern ===");
        GameManager manager1 = GameManager.Instance;
        GameManager manager2 = GameManager.Instance;
        Console.WriteLine("Same instance: " + object.ReferenceEquals(manager1, manager2));
        CoinCollector collector = new CoinCollector();
        EnemyReward reward = new EnemyReward();
        collector.CollectCoin();
        reward.DefeatEnemy();
        manager1.ShowScore();
        manager2.ShowScore();

        Console.WriteLine("\n=== Direct Interaction ===");
        DirectInteraction direct = new DirectInteraction();
        direct.PickUpItem("Gold Coin");

        Console.WriteLine("\n=== Observer Pattern ===");
        EventManager eventManager = new EventManager();
        GameUI ui = new GameUI();
        GameLogger logger = new GameLogger();
        eventManager.Subscribe(ui);
        eventManager.Subscribe(logger);
        Inventory inventory = new Inventory(eventManager);
        inventory.PickUpItem("Health Potion");
        inventory.PickUpItem("Magic Sword");

        Console.WriteLine("\n=== Unsubscribe Test ===");
        eventManager.Unsubscribe(ui);
        Console.WriteLine("UI unsubscribed.");
        inventory.PickUpItem("Shield");

        Console.WriteLine("\n=== Observer Re-subscribe ===");
        eventManager.Subscribe(ui);
        inventory.PickUpItem("Treasure Chest");
    }
}
```

### `Scripts/Patterns/AudioManager.cs`

```csharp
using System;

public sealed class AudioManager
{
    private static readonly AudioManager instance = new AudioManager();
    public static AudioManager Instance => instance;
    public int Volume { get; private set; }
    public string CurrentTrack { get; private set; }

    private AudioManager()
    {
        Volume = 100;
        CurrentTrack = "None";
    }

    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine("Volume: " + Volume + "%");
    }

    public void PlayMusic(string track)
    {
        CurrentTrack = track;
        Console.WriteLine("Playing: " + CurrentTrack);
    }

    public void ShowSettings()
    {
        Console.WriteLine("Current track: " + CurrentTrack);
        Console.WriteLine("Current volume: " + Volume + "%");
    }
}
```

### `Scripts/Patterns/AchievementSystem.cs`

```csharp
using System;
using System.Collections.Generic;

public interface IAchievementObserver
{
    void OnAchievementUnlocked(string achievement);
}

public class AchievementSystem
{
    private readonly List<IAchievementObserver> observers = new List<IAchievementObserver>();
    private readonly HashSet<string> unlocked = new HashSet<string>();

    public void Subscribe(IAchievementObserver observer)
    {
        if (!observers.Contains(observer)) observers.Add(observer);
    }

    public void Unsubscribe(IAchievementObserver observer) { observers.Remove(observer); }

    public void UnlockAchievement(string achievement)
    {
        if (!unlocked.Add(achievement))
        {
            Console.WriteLine("Achievement already unlocked: " + achievement);
            return;
        }

        foreach (IAchievementObserver observer in observers)
            observer.OnAchievementUnlocked(achievement);
    }
}

public class AchievementUI : IAchievementObserver
{
    public void OnAchievementUnlocked(string achievement)
    {
        Console.WriteLine("[UI] Achievement unlocked: " + achievement);
    }
}

public class AchievementLogger : IAchievementObserver
{
    public void OnAchievementUnlocked(string achievement)
    {
        Console.WriteLine("[LOG] New achievement: " + achievement);
    }
}
```

### `IndependentTasks.cs`

```csharp
using System;

public class IndependentTasks
{
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: AudioManager Singleton ===");
        AudioManager audio1 = AudioManager.Instance;
        AudioManager audio2 = AudioManager.Instance;
        Console.WriteLine("Same instance: " + object.ReferenceEquals(audio1, audio2));
        audio1.PlayMusic("Main Theme");
        audio1.SetVolume(75);
        audio2.ShowSettings();

        Console.WriteLine("\n=== Task 2: Achievement Observer ===");
        AchievementSystem achievements = new AchievementSystem();
        AchievementUI ui = new AchievementUI();
        AchievementLogger logger = new AchievementLogger();
        achievements.Subscribe(ui);
        achievements.Subscribe(logger);
        achievements.UnlockAchievement("First Victory");
        achievements.UnlockAchievement("Treasure Hunter");
        achievements.UnlockAchievement("Level 10");

        Console.WriteLine("\n=== Duplicate Achievement Test ===");
        achievements.UnlockAchievement("First Victory");

        Console.WriteLine("\n=== Unsubscribe Test ===");
        achievements.Unsubscribe(ui);
        achievements.UnlockAchievement("Master Warrior");

        Console.WriteLine("\n=== Task 3: Useful Design Patterns ===");
        Console.WriteLine("Singleton: centralized game management.");
        Console.WriteLine("Observer: event notifications and UI updates.");
        Console.WriteLine("Factory: creation of enemies and game objects.");
    }
}
```

### `Program.cs`

```csharp
Lab9_Patterns.Run();
IndependentTasks.Run();
```

## Результати виконання

![Результат основної частини](Screenshots/01-main-result.png)

*Рисунок 1 — фактичний скріншот виконання основної частини.*

| Перевірка | Фактичний результат |
|---|---|
| GameManager: ідентичність посилань | True |
| Спільний рахунок | 60 через обидва посилання |
| Observer | UI та LOG отримали події Health Potion і Magic Sword |
| Відписка UI | Shield отримав лише LOG |
| Повторна підписка | Treasure Chest отримали LOG та UI |
| AudioManager | True, Main Theme, 75% |
| Досягнення | First Victory, Treasure Hunter, Level 10 |
| Повторне досягнення | Achievement already unlocked: First Victory |
| Відписка від досягнень | Master Warrior отримав лише LOG |

Повний текстовий результат, наданий після запуску:

```text
=== Singleton Pattern ===
Same instance: True
Coin collected: +10 points
Enemy defeated: +50 points
Current score: 60
Current score: 60

=== Direct Interaction ===
[UI] Player picked up: Gold Coin
[LOG] Player picked up: Gold Coin

=== Observer Pattern ===
[UI] Player picked up: Health Potion
[LOG] Player picked up: Health Potion
[UI] Player picked up: Magic Sword
[LOG] Player picked up: Magic Sword

=== Unsubscribe Test ===
UI unsubscribed.
[LOG] Player picked up: Shield

=== Observer Re-subscribe ===
[LOG] Player picked up: Treasure Chest
[UI] Player picked up: Treasure Chest

=== Task 1: AudioManager Singleton ===
Same instance: True
Playing: Main Theme
Volume: 75%
Current track: Main Theme
Current volume: 75%

=== Task 2: Achievement Observer ===
[UI] Achievement unlocked: First Victory
[LOG] New achievement: First Victory
[UI] Achievement unlocked: Treasure Hunter
[LOG] New achievement: Treasure Hunter
[UI] Achievement unlocked: Level 10
[LOG] New achievement: Level 10

=== Duplicate Achievement Test ===
Achievement already unlocked: First Victory

=== Unsubscribe Test ===
[LOG] New achievement: Master Warrior

=== Task 3: Useful Design Patterns ===
Singleton: centralized game management.
Observer: event notifications and UI updates.
Factory: creation of enemies and game objects.
```

Окремого скріншота самостійної частини не надано, тому використано фактичний текстовий вивід. Граничні значення гучності та багатопотокові сценарії окремо не перевірялися.

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Вивід перевірки єдиного екземпляра та сповіщень Observer. Рахунок і назви предметів відрізняються від основного консольного прикладу.

![Повідомлення Singleton та Observer.](Screenshots/Unity/07_Lab09_console.png)

*Повідомлення Singleton та Observer.*

## Контрольні запитання

1. **Що таке шаблон проєктування?** Типове рішення поширеної задачі проєктування, яке описує принцип організації класів і об'єктів.
2. **Які є основні групи шаблонів?** Породжувальні, структурні та поведінкові.
3. **У чому різниця між шаблоном і конкретною реалізацією?** Шаблон описує загальну структуру рішення; реалізація — конкретний код, адаптований до мови й задачі.
4. **Яку роль відіграє Singleton у Unity?** Забезпечує спільний доступ до одного екземпляра менеджера, наприклад GameManager або AudioManager. У Unity життєвий цикл менеджера потрібно узгоджувати з життєвим циклом сцен.
5. **Які переваги дають шаблони у великих проєктах?** Зрозуміле розподілення відповідальності, повторне використання рішень, можливість розширення та простіша підтримка, якщо шаблон відповідає задачі.
6. **Як шаблони підвищують повторне використання коду?** Відокремлюють стабільну логіку від змінної, використовують спільні контракти та дозволяють додавати нові реалізації без дублювання спільного механізму.

## Висновки

У ході роботи розглянуто класифікацію шаблонів проєктування та реалізовано Singleton і Observer у консольному застосунку C#. Перевірено спільний стан менеджерів, розсилку ігрових подій, відписку й повторну підписку, а також запобігання дублюванню досягнень. Порівняння з прямими викликами продемонструвало, як інтерфейси зменшують залежність від конкретних класів. Описано застосування Factory в ігрових системах. Отримані результати підтверджують працездатність реалізованих демонстрацій у перевірених сценаріях.
