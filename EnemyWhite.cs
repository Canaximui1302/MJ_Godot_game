using Godot;
using System;

public partial class EnemyWhite : CharacterBody2D
{
	public const float Speed = 200.0f;

    public override void _Ready()
    {
        Vector2 viewportSize = GetViewportRect().Size / 2;

        Position = new Vector2(0, viewportSize.Y);

    }


	public override void _PhysicsProcess(double delta)
	{
		Vector2 movement = new Vector2(Speed, 0);

		Velocity = movement;
		MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			Mj Player = collision.GetCollider() as Mj;

			
			if (Player.color)
				QueueFree();
			else 	
				GetTree().Quit();
		}
	}
}
