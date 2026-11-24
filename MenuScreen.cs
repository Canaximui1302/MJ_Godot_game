using Godot;

public partial class MenuScreen : Control
{
    public override void _Ready()
    {
        GetNode<Label>("CenterContainer/MenuPanel/MarginContainer/MenuStack/HighScoreLabel").Text =
            $"HIGH SCORE: {HighScoreStore.Load()}";
        GetNode<Button>("CenterContainer/MenuPanel/MarginContainer/MenuStack/PlayButton").Pressed += OnPlayPressed;
        GetNode<Button>("CenterContainer/MenuPanel/MarginContainer/MenuStack/QuitButton").Pressed += OnQuitPressed;
    }

    private void OnPlayPressed()
    {
        Error error = GetTree().ChangeSceneToFile("res://main_scene.tscn");
        if (error != Error.Ok)
        {
            GD.PushError($"Could not open the game scene: {error}");
        }
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
