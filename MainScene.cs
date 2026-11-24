using Godot;
using System;
using System.Xml.Serialization;

public partial class MainScene : Node
{
    [Export]
    public PackedScene EnemyScene { get; set; }
    [Export]
    public PackedScene BirdScene { get; set; }
    // private int gameTime = 0;
    private int score = 0;
    private bool gameOver = false;
    private RandomNumberGenerator rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        rng.Randomize();

        GetNode<Timer>("EnemyTimer").Timeout += OnEnemyTimeOut;
        GetNode<Timer>("BirdTimer").Timeout += OnBirdTimeOut;
        // GetNode<Timer>("GameTimer").Timeout += GameTimeOut;

        AnimatedSprite2D BG = GetNode<AnimatedSprite2D>("BG");
        BG.Play("default");
    }


    // private void GameTimeOut()
    // {
    //     gameTime++;
    //     int m = (int)(gameTime / 60f);
    //     int s = gameTime - m * 60;
    //     GetNode<Label>("CanvasLayer/Control/Label").Text = m.ToString("D2") + ":" + s.ToString("D2");
    // }

    private void OnEnemyDie()
    {
        score++;
        HighScoreStore.SaveIfHigher(score);
        GetNode<Label>("CanvasLayer/Control/Label").Text = score.ToString();
    }


    private void StartSpawnTimer1()
    {
        Timer timer = GetNode<Timer>("EnemyTimer");

        timer.WaitTime = rng.RandfRange(0.7f, 1.0f);
        timer.Start();
    }

    private void StartSpawnTimer2()
    {
        Timer timer = GetNode<Timer>("BirdTimer");

        timer.WaitTime = rng.RandfRange(0.5f, 1.0f);
        timer.Start();
    }

    private void OnEnemyTimeOut()
    {
        if (gameOver)
            return;

        SpawnEnemy1();
        if (!gameOver)
            StartSpawnTimer1();
    }

    private void OnBirdTimeOut()
    {
        if (gameOver)
            return;

        SpawnEnemy2();
        if (!gameOver)
            StartSpawnTimer2();
    }

    private void OnGameOver()
    {
        if (gameOver)
            return;

        gameOver = true;
        GetNode<Timer>("EnemyTimer").Stop();
        GetNode<Timer>("BirdTimer").Stop();
        CallDeferred(nameof(ReturnToMenu));
    }

    private void ReturnToMenu()
    {
        Error error = GetTree().ChangeSceneToFile("res://menu.tscn");
        if (error != Error.Ok)
            GD.PushError($"Could not return to the menu: {error}");
    }

    private void SpawnEnemy1()
    {
        
        Enemy enemy = EnemyScene.Instantiate<Enemy>();
        enemy.Die += OnEnemyDie;
        enemy.GameOver += OnGameOver;

        float x = rng.RandiRange(0, 1);
        Vector2 size = GetViewport().GetVisibleRect().Size;

        if (x == 1)
            enemy.Speed = -enemy.Speed;
        x = size.X * x;
        enemy.Position = new Vector2(x, 488);

        AddChild(enemy);
    }

    private void SpawnEnemy2()
    {
        
        Bird bird = BirdScene.Instantiate<Bird>();
        bird.GameOver += OnGameOver;
        
        Vector2 size = GetViewport().GetVisibleRect().Size;
        float x = rng.RandiRange(0, (int)size.X);
        bird.Position = new Vector2(x, 0);

        AddChild(bird);
    }
}
