# Лабораторна робота №18

**Дисципліна:** Інженерія програмного забезпечення

**Тема:** Патерн Composite: створення ієрархічних структур об’єктів

**Автор:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д

## Мета, теорія та хід роботи

Мета — побудувати дерево ігрових об’єктів зі спільною операцією Render() та дерево UI з керуванням видимістю.

1. IGameComponent — контракт; Enemy, Tree, Building — листки; Group — контейнер.
2. Група Level містить Enemy, Forest з двома деревами та Building. Render() рекурсивно проходить вкладені групи; відступ відображає глибину.
3. Самостійна робота: Panel, Button і TextElement мають спільний тип UIComponent. Метод Show() відображає видимі вузли. Hide() приховує гілку, ShowBranch() відновлює її.
4. Заборонено створення циклу у дереві, додано перевірки кількості видимих вузлів.

## Архітектура

```mermaid
flowchart TD
  Level --> Enemy
  Level --> Forest
  Level --> Building
  Forest --> Tree1
  Forest --> Tree2
```

## Програмна реалізація

[Класи патерна](Scripts/Patterns.cs) · [Головна програма та перевірки](Program.cs).

```csharp
public interface IGameComponent { void Render(int depth = 0); }
public sealed class Enemy : IGameComponent { public void Render(int depth = 0) => Console.WriteLine(new string(' ',depth*2)+"Render Enemy"); }
public sealed class Tree(string name) : IGameComponent { public void Render(int depth = 0) => Console.WriteLine(new string(' ',depth*2)+"Render "+name); }
public sealed class Building : IGameComponent { public void Render(int depth = 0) => Console.WriteLine(new string(' ',depth*2)+"Render Building"); }
public sealed class Group(string name) : IGameComponent
{
    private readonly List<IGameComponent> children = new();
    private bool Contains(IGameComponent item) => ReferenceEquals(this,item) || children.Any(c => ReferenceEquals(c,item) || c is Group g && g.Contains(item));
    public void Add(IGameComponent item)
    {
        if (item is Group g && g.Contains(this)) throw new ArgumentException("Cycle forbidden");
        if (!children.Contains(item)) children.Add(item);
    }
    public bool Remove(IGameComponent item) => children.Remove(item);
    public void Render(int depth = 0)
    {
        Console.WriteLine(new string(' ',depth*2)+"Render Group: "+name);
        foreach (var child in children) child.Render(depth+1);
    }
}
public abstract class UIComponent(string name)
{
    public string Name { get; } = name;
    public bool Visible { get; private set; } = true;
    public void Hide() => Visible = false;
    public void ShowBranch() => Visible = true;
    public abstract void Show(int depth = 0);
    public abstract int CountVisible();
}
public sealed class Button(string name) : UIComponent(name)
{
    public override void Show(int depth = 0) { if (Visible) Console.WriteLine(new string(' ',depth*2)+"Button: "+Name); }
    public override int CountVisible() => Visible ? 1 : 0;
}
public sealed class TextElement(string name) : UIComponent(name)
{
    public override void Show(int depth = 0) { if (Visible) Console.WriteLine(new string(' ',depth*2)+"Text: "+Name); }
    public override int CountVisible() => Visible ? 1 : 0;
}
public sealed class Panel(string name) : UIComponent(name)
{
    private readonly List<UIComponent> children = new();
    private bool Contains(UIComponent item) => ReferenceEquals(this,item) || children.Any(c => ReferenceEquals(c,item) || c is Panel p && p.Contains(item));
    public void Add(UIComponent item)
    {
        if (item is Panel p && p.Contains(this)) throw new ArgumentException("Cycle forbidden");
        if (!children.Contains(item)) children.Add(item);
    }
    public override void Show(int depth = 0)
    {
        if (!Visible) return;
        Console.WriteLine(new string(' ',depth*2)+"Panel: "+Name);
        foreach(var child in children) child.Show(depth+1);
    }
    public override int CountVisible() => Visible ? 1 + children.Sum(c => c.CountVisible()) : 0;
}
```

## Запуск та перевірка

```powershell
dotnet run --project Lab18_Composite
```

Команда виконується з кореня репозиторію. [Очікуваний результат](ExpectedResults.md). Автоматичні перевірки в програмі завершуються помилкою, якщо результат не відповідає очікуваному. Фактичний запуск цього коду ще не підтверджено.

## Ілюстрації та межі реалізації

Наданий скріншот належить окремому Unity-проєкту та містить змішаний журнал. Він ілюструє ієрархію, але не підтверджує виконання цього .NET-проєкту. Render і Show виводять дерево в консоль, а не малюють об’єкти Unity.

![Наданий скріншот Unity: об’єкти сцени та рекурсивні повідомлення Render](Screenshots/13_Lab18_composite_hierarchy.png)

*Наданий скріншот Unity: об’єкти сцени та рекурсивні повідомлення Render*

## Контрольні запитання

**1. У чому суть Composite?**

Єдиний інтерфейс для листків і груп, що утворюють дерево.

**2. Хто виконує Leaf і Composite?**

Enemy, Tree, Building є листками; Group — контейнер.

**3. Як працює рекурсія?**

Контейнер викликає Render() для кожної дитини, включно з контейнерами.

**4. Приклади в Unity?**

Ієрархія GameObject, вкладені панелі Canvas, групи елементів сцени.

**5. Переваги та недоліки?**

Єдине керування деревом, але потрібні контроль циклів та уважність до глибини і структури.

## Висновки

Composite дає змогу однаково обробляти листки та групи, рекурсивно проходити вкладені елементи й керувати видимістю гілок. Важливо уникати циклів.
