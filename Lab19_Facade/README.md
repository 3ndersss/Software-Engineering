# Лабораторна робота №19

**Дисципліна:** Інженерія програмного забезпечення

**Тема:** Патерн Facade: спрощення взаємодії зі складними підсистемами

**Автор:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д

## Мета, теорія та хід роботи

Мета — надати клієнту єдиний інтерфейс для запуску й завершення гри та бою.

1. AudioSystem, SaveSystem та UISystem моделюють підсистеми. GameFacade координує порядок викликів StartGame() і ExitGame().
2. GameController використовує тільки фасад. AnalyticsSystem підключено всередині фасаду, без зміни клієнтського контракту.
3. Самостійна робота: BattleFacade об’єднує анімацію, звук, розрахунок шкоди та UI. StartBattle(35,10) обчислює 25 одиниць шкоди, EndBattle() завершує ефекти.
4. EventLog зберігає порядок дій; перевірки зіставляють його з очікуваною послідовністю. У прямому прикладі клієнт окремо звертається до трьох підсистем, а у фасадному — до одного методу. Це порівняння залежностей, а не вимірювання швидкодії.

## Архітектура

```mermaid
flowchart TD
  GameController --> GameFacade
  GameFacade --> AudioSystem
  GameFacade --> SaveSystem
  GameFacade --> UISystem
  GameFacade --> AnalyticsSystem
  BattleFacade --> AnimationSystem
  BattleFacade --> DamageSystem
  BattleFacade --> AudioSystem
  BattleFacade --> UISystem
```

## Програмна реалізація

[Класи патерна](Scripts/Patterns.cs) · [Головна програма та перевірки](Program.cs).

```csharp
// Ordered log shared by all subsystems.
public sealed class EventLog
{
    public List<string> Entries { get; } = new();
    public void Add(string message) { Entries.Add(message); Console.WriteLine(message); }
}
public sealed class AudioSystem(EventLog log)
{
    public void PlayMusic() => log.Add("Playing background music...");
    public void StopMusic() => log.Add("Stopping music...");
    public void PlayBattle() => log.Add("Battle sound started");
    public void StopBattle() => log.Add("Battle sound stopped");
}
public sealed class SaveSystem(EventLog log)
{
    public void SaveGame() => log.Add("Game saved!");
    public void LoadGame() => log.Add("Game loaded!");
}
public sealed class UISystem(EventLog log)
{
    public void ShowMainMenu() => log.Add("Main Menu displayed");
    public void ShowBattle() => log.Add("Battle UI displayed");
    public void ShowDamage(int amount) => log.Add($"Damage: {amount}");
    public void HideBattle() => log.Add("Battle UI hidden");
}
public sealed class AnalyticsSystem(EventLog log) { public void Track(string action) => log.Add("Analytics: " + action); }
public sealed class GameFacade(EventLog log)
{
    private readonly AudioSystem audio = new(log);
    private readonly SaveSystem save = new(log);
    private readonly UISystem ui = new(log);
    private readonly AnalyticsSystem analytics = new(log);
    public void StartGame() { audio.PlayMusic(); ui.ShowMainMenu(); save.LoadGame(); analytics.Track("StartGame"); log.Add("Game started through Facade"); }
    public void ExitGame() { save.SaveGame(); audio.StopMusic(); analytics.Track("ExitGame"); log.Add("Game exited through Facade"); }
}
public sealed class GameController(GameFacade game)
{
    public void Start() => game.StartGame();
    public void Exit() => game.ExitGame();
}
public sealed class AnimationSystem(EventLog log)
{
    public void Start() => log.Add("Battle animation started");
    public void Stop() => log.Add("Battle animation stopped");
}
public sealed class DamageSystem { public int Calculate(int attack, int defense) => Math.Max(0,attack-defense); }
public sealed class BattleFacade(EventLog log)
{
    private readonly AnimationSystem animation = new(log);
    private readonly AudioSystem audio = new(log);
    private readonly DamageSystem damage = new();
    private readonly UISystem ui = new(log);
    public int StartBattle(int attack, int defense)
    {
        log.Add("Battle started"); animation.Start(); audio.PlayBattle(); ui.ShowBattle();
        int amount = damage.Calculate(attack,defense); ui.ShowDamage(amount); return amount;
    }
    public void EndBattle() { animation.Stop(); audio.StopBattle(); ui.HideBattle(); log.Add("Battle ended"); }
}
```

## Запуск та перевірка

```powershell
dotnet run --project Lab19_Facade
```

Команда виконується з кореня репозиторію. [Очікуваний результат](ExpectedResults.md). Автоматичні перевірки в програмі завершуються помилкою, якщо результат не відповідає очікуваному. Фактичний запуск цього коду ще не підтверджено.

## Ілюстрації та межі реалізації

Зображення є ілюстрацією, не справжнім скріншотом. Аудіо, UI, анімація і збереження гри імітуються повідомленнями; реального запису сейву та аудіовідтворення немає.

![Згенерований концептуальний макет Unity: виклики ігрових підсистем](Screenshots/Lab19_Unity_mockup.png)

*Згенерований концептуальний макет Unity: виклики ігрових підсистем*

## Контрольні запитання

**1. Ідея Facade?**

Єдиний спрощений API для складного набору підсистем.

**2. Які проблеми вирішує?**

Знижує кількість залежностей клієнта й централізує координацію.

**3. Основні елементи?**

Client, Facade, Subsystem classes.

**4. Чим відрізняється від Adapter?**

Facade спрощує роботу з системою, Adapter узгоджує несумісні інтерфейси.

**5. Застосування в Unity?**

Запуск рівня, збереження гри, керування меню, координація бойових ефектів.

## Висновки

Facade зменшує кількість прямих залежностей клієнта та централізує порядок дій. Необхідно уникати перенесення всієї логіки в один надмірно великий фасад. 