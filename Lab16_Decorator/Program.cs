static void Check(bool condition) { if (!condition) throw new Exception("Test failed"); }
Console.WriteLine("=== Weapon Decorator ===");
IWeapon sword = new BasicWeapon();
IWeapon combined = new IceDecorator(new FireDecorator(sword));
combined.Attack();
Console.WriteLine($"Damage: {combined.Damage}");
Check(sword.Damage == 20 && combined.Damage == 35);
Console.WriteLine("=== Armor Decorator ===");
var controller = new ArmorController();
controller.ToggleShield(); controller.ToggleRegeneration();
IArmor armor = controller.Build(); armor.Describe();
Console.WriteLine($"Protection: {armor.Protection}; Healing: {armor.Healing}");
Check(armor.Protection == 25 && armor.Healing == 5);
controller.ToggleShield(); armor = controller.Build(); armor.Describe();
Console.WriteLine($"Protection: {armor.Protection}; Healing: {armor.Healing}");
Check(armor.Protection == 10 && armor.Healing == 5);
Console.WriteLine("All checks passed.");
if (args.Contains("--interactive"))
{
    while (true)
    {
        Console.Write("1 - Shield; 2 - Regeneration; 0 - Exit: ");
        var key = Console.ReadLine(); if (key is null or "0") break;
        if (key == "1") controller.ToggleShield(); else if (key == "2") controller.ToggleRegeneration(); else continue;
        armor = controller.Build(); armor.Describe();
        Console.WriteLine($"Protection: {armor.Protection}; Healing: {armor.Healing}");
    }
}
