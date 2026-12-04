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
