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
