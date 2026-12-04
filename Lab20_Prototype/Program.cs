using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
static void Check(bool ok) { if (!ok) throw new Exception("Test failed"); }
Console.WriteLine("=== Enemy Prototype ===");
EnemyPrototype[] templates = { new Goblin(), new Troll(), new Orc() };
var army = new List<EnemyPrototype>();
foreach(var template in templates)
{
    for(int i=1;i<=2;i++)
    {
        var clone=template.Clone(); clone.Name += "_"+i;
        Check(!ReferenceEquals(template,clone) && clone.GetType()==template.GetType());
        army.Add(clone); clone.Show();
    }
}
Check(army.Count==6);
Console.WriteLine("=== Modify clone ===");
army[0].Color="Yellow"; army[0].Size=2; army[0].Health=75;
army[0].Show(); templates[0].Show();
Check(templates[0].Health==100 && templates[0].Color=="Green" && templates[0].Size==1);
Console.WriteLine("=== Artifact Prototype ===");
Artifact[] artifacts={new("Sword",35,new[]{"Melee"}),new("Shield",20,new[]{"Defense"}),new("Potion",50,new[]{"Healing"})};
foreach(var artifact in artifacts)
{
    var copy=artifact.Clone(); copy.Name += "_copy"; copy.Effects.Add("Bonus"); copy.Show();
    Check(!ReferenceEquals(copy.Effects,artifact.Effects) && artifact.Effects.Count==1);
}
Console.WriteLine("All checks passed.");
