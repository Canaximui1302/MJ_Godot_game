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
    }

    private void SpawnEnemy()
    {
        Enemy enemy = EnemyScene.Instantiate<Enemy>();

        enemy.Position = new Vector2(
            0,
            rng.RandfRange(50, 550)
        );

        GetNode<Node2D>("EnemyContainer").AddChild(enemy);
    }
}
