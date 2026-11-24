using Godot;

public static class HighScoreStore
{
    private const string SavePath = "user://high_score.cfg";
    private const string Section = "scores";
    private const string Key = "highest";

    public static int Load()
    {
        ConfigFile config = new ConfigFile();
        Error error = config.Load(SavePath);
        if (error == Error.FileNotFound)
            return 0;
        if (error != Error.Ok)
        {
            GD.PushError($"Could not load the high score: {error}");
            return 0;
        }

        return (int)config.GetValue(Section, Key, 0);
    }

    public static void SaveIfHigher(int score)
    {
        ConfigFile config = new ConfigFile();
        Error loadError = config.Load(SavePath);
        if (loadError != Error.Ok && loadError != Error.FileNotFound)
        {
            GD.PushError($"Could not load the high score: {loadError}");
            return;
        }

        int highScore = loadError == Error.FileNotFound
            ? 0
            : (int)config.GetValue(Section, Key, 0);
        if (score <= highScore)
            return;

        config.SetValue(Section, Key, score);
        Error saveError = config.Save(SavePath);
        if (saveError != Error.Ok)
            GD.PushError($"Could not save the high score: {saveError}");
    }
}
