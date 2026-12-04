static void Check(bool ok) { if (!ok) throw new Exception("Test failed"); }
Console.WriteLine("=== Scene Composite ===");
var level = new Group("Level"); var forest = new Group("Forest");
level.Add(new Enemy()); forest.Add(new Tree("Tree1")); forest.Add(new Tree("Tree2"));
level.Add(forest); level.Add(new Building()); level.Render();
try { forest.Add(level); throw new Exception("Expected cycle rejection"); }
catch (ArgumentException) { Console.WriteLine("Cycle rejected"); }
Console.WriteLine("=== UI Composite ===");
var root = new Panel("MainMenu"); var settings = new Panel("Settings");
root.Add(new Button("Play")); settings.Add(new TextElement("Volume")); settings.Add(new Button("Back")); root.Add(settings);
root.Show(); Check(root.CountVisible() == 5);
Console.WriteLine("=== Hide Settings ==="); settings.Hide(); root.Show(); Check(root.CountVisible() == 2);
Console.WriteLine("=== Restore Settings ==="); settings.ShowBranch(); root.Show(); Check(root.CountVisible() == 5);
Console.WriteLine("All checks passed.");
