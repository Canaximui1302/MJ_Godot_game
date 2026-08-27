using Godot;
using System;

public partial class MainScene : Node
{
    // Don't forget to rebuild the project so the editor knows about the new export variable.

    [Export]
    public PackedScene EnemyScene { get; set; }

    private RandomNumberGenerator rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        rng.Randomize();

        GetNode<Timer>("Timer").Timeout += OnTimeOut;

        // AnimatedSprite2D BG = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        // BG.Play("default");
    }

    private void OnTimeOut()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        
        Enemy enemy = EnemyScene.Instantiate<Enemy>();

        float x = rng.RandiRange(0, 1);
        Vector2 size = GetViewport().GetVisibleRect().Size;

        if (x == 1)
            enemy.Speed = -enemy.Speed;
        x = size.X * x;
        enemy.Position = new Vector2(x, 568);

        AddChild(enemy);
    }
}
