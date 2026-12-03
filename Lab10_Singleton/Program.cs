if (args.Length > 0 && args[0] == "--load-settings")
{
    SettingsManager.Instance.Load();
    SettingsManager.Instance.ShowSettings();
}
else
{
    Lab10_Singleton.Run();
    IndependentTasks.Run();
}