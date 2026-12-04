# Лабораторна робота №20

**Дисципліна:** Інженерія програмного забезпечення

**Тема:** Патерн Prototype: клонування об’єктів у програмних системах

**Автор:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д

## Мета, теорія та хід роботи

Мета — створювати нові об’єкти на основі налаштованих прототипів та перевіряти незалежність копій.

1. EnemyPrototype визначає Clone(), а Goblin, Troll і Orc реалізують копіювання через MemberwiseClone(). Поля в цьому прикладі є значеннями або незмінними рядками.
2. Список прототипів використовується для генерації армії з шести ворогів. Перевіряється відмінність посилань і збереження конкретного типу.
3. Після клонування змінюються колір, розмір і HP першого ворога; вихідний прототип залишається незмінним.
4. Самостійна робота: Artifact створює копії меча, щита й зілля. Змінюваний список Effects копіюється окремо, щоб модифікації клона не впливали на шаблон.
5. Приклад Unity: [EnemySpawner](UnityExamples/EnemySpawner.cs), [ArtifactTemplate](UnityExamples/ArtifactTemplate.cs) та [ArtifactCloneDemo](UnityExamples/ArtifactCloneDemo.cs). Clone() у .NET керує копіюванням полів; Instantiate() в Unity створює копію GameObject або ScriptableObject за правилами рушія. Зовнішні посилання на ресурси можуть залишатися спільними.

## Архітектура

```mermaid
flowchart TD
  EnemyPrototype --> Goblin
  EnemyPrototype --> Troll
  EnemyPrototype --> Orc
  Goblin --> G1[Goblin clone 1]
  Goblin --> G2[Goblin clone 2]
  Artifact --> Copy[Artifact clone with independent Effects]
```

## Програмна реалізація

[Класи патерна](Scripts/Patterns.cs) · [Головна програма та перевірки](Program.cs).

```csharp
public abstract class EnemyPrototype
{
    public string Name { get; set; } = "Enemy";
    public int Health { get; set; }
    public string Color { get; set; } = "White";
    public double Size { get; set; } = 1;
    public abstract EnemyPrototype Clone();
    public void Show() => Console.WriteLine($"{Name}: HP={Health}, Color={Color}, Size={Size:0.0}");
}
public sealed class Goblin : EnemyPrototype
{
    public Goblin() { Name="Goblin"; Health=100; Color="Green"; }
    public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
}
public sealed class Troll : EnemyPrototype
{
    public Troll() { Name="Troll"; Health=180; Color="Red"; Size=1.5; }
    public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
}
public sealed class Orc : EnemyPrototype
{
    public Orc() { Name="Orc"; Health=140; Color="Blue"; }
    public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
}
public sealed class Artifact(string name, int power, IEnumerable<string> effects)
{
    public string Name { get; set; } = name;
    public int Power { get; set; } = power;
    public List<string> Effects { get; } = new(effects);
    // Deep copy of mutable list, not a shared reference.
    public Artifact Clone() => new(Name,Power,Effects);
    public void Show() => Console.WriteLine($"{Name}: Power={Power}, Effects={string.Join(", ",Effects)}");
}
```

## Запуск та перевірка

```powershell
dotnet run --project Lab20_Prototype
```

Команда виконується з кореня репозиторію. [Очікуваний результат](ExpectedResults.md). Автоматичні перевірки в програмі завершуються помилкою, якщо результат не відповідає очікуваному. Фактичний запуск цього коду ще не підтверджено.

## Ілюстрації та межі реалізації

Скріншоти отримані від користувача з іншого тестового проєкту. Кількість та параметри видимих об’єктів не зобов’язані збігатися з шістьма клонами у підготовленому .NET-прикладі. Unity-приклади додано як вихідний код, без перевіреного запуску в рушії.

![Наданий скріншот Unity: екземпляри Enemy_0–Enemy_4](Screenshots/14_Lab20_prototype_clones.png)

*Наданий скріншот Unity: екземпляри Enemy_0–Enemy_4*

![Наданий скріншот Unity: клони, Hierarchy та Inspector](Screenshots/15_Lab20_inspector.png)

*Наданий скріншот Unity: клони, Hierarchy та Inspector*

## Контрольні запитання

**1. Ідея Prototype?**

Створення об’єкта шляхом копіювання налаштованого екземпляра.

**2. Яку проблему вирішує?**

Спрощує повторне створення об’єктів з однаковими базовими параметрами.

**3. Як реалізується без Unity?**

Через Clone(), MemberwiseClone() або явне глибоке копіювання.

**4. Приклади в Unity?**

Instantiate() для префабів ворогів, предметів та ScriptableObject.

**5. Обмеження?**

Поверхнева копія може розділяти змінювані посилання, глибоке копіювання потребує додаткової логіки та ресурсів.

## Висновки

Prototype дозволяє повторно використовувати налаштовані шаблони. Для змінюваних об’єктів необхідно явно визначати глибину копіювання. 
