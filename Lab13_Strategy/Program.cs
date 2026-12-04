var player = new Player();
IAttackStrategy[] attacks = { new MeleeAttack(), new RangedAttack(), new MagicAttack(), new IceAttack() };
IMovementStrategy[] movement = { new SlowMovement(), new FastMovement(), new DashMovement() };
var enemies = new[] { new Enemy("Goblin", movement[0]), new Enemy("Troll", movement[1]), new Enemy("Orc", movement[2]) };
if (!args.Contains("--interactive"))
{
    foreach (var attack in attacks) { player.SetStrategy(attack); player.Attack(); }
    foreach (var enemy in enemies) enemy.Move();
    enemies[0].SetStrategy(movement[2]); enemies[0].Move();
    if (enemies[0].Position != 7) throw new Exception("Movement check failed");
    Console.WriteLine("Checks passed");
}
else
{
    Console.WriteLine("1-4: attack; 5-7: change Goblin movement; M: move enemies; Q: exit");
    while (true)
    {
        var key = Console.ReadKey(true).KeyChar;
        if (char.ToLowerInvariant(key) == 'q') break;
        if (key >= '1' && key <= '4') { player.SetStrategy(attacks[key-'1']); player.Attack(); }
        if (key >= '5' && key <= '7') enemies[0].SetStrategy(movement[key-'5']);
        if (char.ToLowerInvariant(key) == 'm') foreach (var enemy in enemies) enemy.Move();
    }
}
