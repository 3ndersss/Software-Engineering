# Лабораторна робота №15

**Тема:** Патерн Command: реалізація команд, історії дій та відміни операцій.

**Мета:** дослідити принцип роботи Command, реалізувати основні та самостійні завдання методички у C#.

**Середовище:** .NET 8, VS Code.  Unity.


## Хід роботи

ICommand визначає Execute та Undo. MoveCommand змінює позицію Player, Invoker зберігає історію у стеку; Undo переносить команду у стек redo, Redo виконує її повторно. Нова команда очищує redo. ClearHistory очищує обидва стеки, не скасовуючи вже виконані дії. Самостійна частина: DrawingCanvas зберігає умовні штрихи як рядки, DrawLineCommand додає і видаляє останній штрих; DeleteCommand змінює Active об’єкта та відновлює попередній стан. H показує історію у хронологічному порядку. Клавіші замінюють UI-кнопки. Реальне малювання на Unity Canvas і знищення GameObject не виконуються.

## Код

Повні файли: [класи патерна](Scripts/CommandPattern.cs), [головна програма](Program.cs).

```csharp
using System.Numerics;
public interface ICommand { string Name { get; } void Execute(); void Undo(); }
public sealed class Player { public Vector3 Position { get; set; } }
public sealed class MoveCommand(Player player, Vector3 direction) : ICommand
{
    public string Name => $"Move {direction}";
    public void Execute() { player.Position += direction; Console.WriteLine($"Move: {player.Position}"); }
    public void Undo() { player.Position -= direction; Console.WriteLine($"Undo move: {player.Position}"); }
}
public sealed class DrawingCanvas
{
    public List<string> Lines { get; } = new();
}
public sealed class DrawLineCommand(DrawingCanvas canvas, string line) : ICommand
{
    private int index;
    public string Name => $"Draw {line}";
    public void Execute() { index = canvas.Lines.Count; canvas.Lines.Add(line); Console.WriteLine($"Draw: {line}"); }
    public void Undo() { canvas.Lines.RemoveAt(index); Console.WriteLine($"Undo draw: {line}"); }
}
public sealed class SceneObject(string name)
{
    public string Name { get; } = name;
    public bool Active { get; set; } = true;
}
public sealed class DeleteCommand(SceneObject target) : ICommand
{
    private bool previous;
    public string Name => $"Delete {target.Name}";
    public void Execute() { previous = target.Active; target.Active = false; Console.WriteLine($"Deleted: {target.Name}"); }
    public void Undo() { target.Active = previous; Console.WriteLine($"Restored state: {target.Name} = {target.Active}"); }
}
public sealed class CommandInvoker
{
    private readonly Stack<ICommand> history = new();
    private readonly Stack<ICommand> redo = new();
    public int Count => history.Count;
    public void ExecuteCommand(ICommand command) { command.Execute(); history.Push(command); redo.Clear(); }
    public void UndoLast()
    {
        if (history.TryPop(out var command)) { command.Undo(); redo.Push(command); }
        else Console.WriteLine("Nothing to undo");
    }
    public void RedoLast()
    {
        if (redo.TryPop(out var command)) { command.Execute(); history.Push(command); }
        else Console.WriteLine("Nothing to redo");
    }
    public void ClearHistory() { history.Clear(); redo.Clear(); Console.WriteLine("History cleared"); }
    public void ShowHistory()
    {
        Console.WriteLine($"History ({history.Count}):");
        foreach (var command in history.Reverse()) Console.WriteLine(command.Name);
    }
}
```

## Запуск

```powershell
dotnet run
dotnet run -- --interactive
```

Перший запуск виконує демонстраційний сценарій з автоматичними перевірками. Другий — керування з клавіатури (Q для виходу).

## Очікувані результати

- Рух вперед, вперед, назад: Z = 1; Undo → 2; Redo → 1.
- Два штрихи, Undo залишає один.
- Delete → Active false; Undo → true; Redo → false.
- Історія відображається, очищення залишає 0 команд.
- Checks passed.



## Контрольні запитання

1. **Ідея Command?**
   Інкапсуляція дії у вигляді об’єкта.

2. **Основні складові?**
   Command, ConcreteCommand, Invoker, Receiver.

3. **Задачі у Unity?**
   Керування клавішами, історія, макрокоманди, редактори.

4. **Undo/Redo?**
   Два стеки; Undo скасовує дію, Redo повторює; нова дія очищує redo.

5. **Відмінність від делегатів і подій?**
   Команда зберігає дані дії та логіку скасування, а делегат представляє виклик методу; подія повідомляє підписників.

## Висновки

Реалізація Command демонструє розподіл відповідальності та можливість розширення поведінки через окремі класи. Працездатність підготовленого коду слід підтвердити запуском; функції Unity не перевірено.
