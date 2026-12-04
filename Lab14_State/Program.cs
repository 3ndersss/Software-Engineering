var player = new Player(); player.SetState(new IdleState()); player.Update();
var enemy = new Enemy();
if (!args.Contains("--interactive"))
{
    player.SetState(new RunState()); player.Update(); player.SetState(new JumpState()); player.Update(); player.SetState(new IdleState());
    foreach (double d in new[] { 12.0, 6.0, 1.0, 4.0, 10.0 }) enemy.Tick(d);
    if (enemy.StateName != "Patrol") throw new Exception("FSM check failed");
    Console.WriteLine("Checks passed");
}
else
{
    Console.WriteLine("1 Idle; 2 Run; 3 Jump; 4 distance 12; 5 distance 6; 6 distance 1; Q exit");
    while (true)
    {
        var key = Console.ReadKey(true).KeyChar;
        if (char.ToLowerInvariant(key) == 'q') break;
        switch (key)
        {
            case '1': player.SetState(new IdleState()); player.Update(); break;
            case '2': player.SetState(new RunState()); player.Update(); break;
            case '3': player.SetState(new JumpState()); player.Update(); break;
            case '4': enemy.Tick(12); break;
            case '5': enemy.Tick(6); break;
            case '6': enemy.Tick(1); break;
        }
    }
}
