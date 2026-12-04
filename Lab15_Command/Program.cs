using System.Numerics;
var player = new Player(); var invoker = new CommandInvoker(); var canvas = new DrawingCanvas(); var target = new SceneObject("Cube");
void Move(float z) => invoker.ExecuteCommand(new MoveCommand(player, new Vector3(0,0,z)));
if (!args.Contains("--interactive"))
{
    Move(1); Move(1); Move(-1); invoker.UndoLast(); invoker.RedoLast();
    if (player.Position.Z != 1) throw new Exception("Movement check failed");
    invoker.ExecuteCommand(new DrawLineCommand(canvas, "(0,0) -> (2,3)"));
    invoker.ExecuteCommand(new DrawLineCommand(canvas, "(2,3) -> (4,1)")); invoker.UndoLast();
    if (canvas.Lines.Count != 1) throw new Exception("Draw check failed");
    invoker.ExecuteCommand(new DeleteCommand(target)); invoker.UndoLast();
    if (!target.Active) throw new Exception("Restore check failed");
    invoker.RedoLast(); if (target.Active) throw new Exception("Delete redo failed");
    invoker.UndoLast(); invoker.ShowHistory(); invoker.ClearHistory(); invoker.UndoLast(); invoker.RedoLast();
    if (invoker.Count != 0) throw new Exception("History check failed");
    Console.WriteLine("Checks passed");
}
else
{
    Console.WriteLine("W/S move; Z undo; Y redo; L draw; D delete; H history; C clear; Q exit");
    while (true)
    {
        switch (char.ToLowerInvariant(Console.ReadKey(true).KeyChar))
        {
            case 'q': return;
            case 'w': Move(1); break;
            case 's': Move(-1); break;
            case 'z': invoker.UndoLast(); break;
            case 'y': invoker.RedoLast(); break;
            case 'l': invoker.ExecuteCommand(new DrawLineCommand(canvas, "(0,0) -> (2,3)")); break;
            case 'd': invoker.ExecuteCommand(new DeleteCommand(target)); break;
            case 'h': invoker.ShowHistory(); break;
            case 'c': invoker.ClearHistory(); break;
        }
    }
}
