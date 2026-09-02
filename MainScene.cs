using Godot;
using System;

public partial class MainScene : Node
{
    [Export]
    public PackedScene EnemyScene { get; set; }

    [Export]
    public PackedScene BirdScene { get; set; }

    private RandomNumberGenerator rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        rng.Randomize();

        GetNode<Timer>("Timer").Timeout += OnTimeOut;

        AnimatedSprite2D BG = GetNode<AnimatedSprite2D>("BG");
        BG.Play("default");
    }

    private void StartSpawnTimer1()
    {
        Timer timer = GetNode<Timer>("Timer");

        timer.WaitTime = rng.RandfRange(0.7f, 1.0f);
        timer.Start();
    }

    private void StartSpawnTimer2()
    {
        Timer timer = GetNode<Timer>("Timer");

        timer.WaitTime = rng.RandfRange(1.0f, 2.0f);
        timer.Start();
    }

    private void OnTimeOut()
    {
        SpawnEnemy1();
        StartSpawnTimer1();

        SpawnEnemy2();
        StartSpawnTimer2();
    }

    

    private void SpawnEnemy1()
    {
        
        Enemy enemy = EnemyScene.Instantiate<Enemy>();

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
        
        Vector2 size = GetViewport().GetVisibleRect().Size;
        float x = rng.RandiRange(0, (int)size.X);
        bird.Position = new Vector2(x, 0);

        AddChild(bird);
    }
}
