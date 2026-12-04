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
