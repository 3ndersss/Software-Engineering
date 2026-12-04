static void Check(bool ok) { if (!ok) throw new Exception("Test failed"); }
Console.WriteLine("=== Game Facade ===");
var log = new EventLog(); var controller = new GameController(new GameFacade(log));
controller.Start(); controller.Exit();
Check(log.Entries.SequenceEqual(new[]{"Playing background music...","Main Menu displayed","Game loaded!","Analytics: StartGame","Game started through Facade","Game saved!","Stopping music...","Analytics: ExitGame","Game exited through Facade"}));
Console.WriteLine("=== Battle Facade ===");
var battleLog = new EventLog(); var battle = new BattleFacade(battleLog);
Check(battle.StartBattle(35,10) == 25); battle.EndBattle();
Check(battleLog.Entries.SequenceEqual(new[]{"Battle started","Battle animation started","Battle sound started","Battle UI displayed","Damage: 25","Battle animation stopped","Battle sound stopped","Battle UI hidden","Battle ended"}));
Console.WriteLine("=== Direct interaction comparison ===");
var directLog = new EventLog(); var audio = new AudioSystem(directLog); var ui = new UISystem(directLog); var save = new SaveSystem(directLog);
audio.PlayMusic(); ui.ShowMainMenu(); save.LoadGame();
Console.WriteLine("Direct client: 3 subsystem calls; facade client: 1 StartGame call.");
Console.WriteLine("All checks passed.");
