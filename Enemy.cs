using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	[Signal]
	public delegate void DieEventHandler();
	[Signal]
	public delegate void GameOverEventHandler();
	public float Speed = 250.0f;
	public float Falling_speed = 400.0f;
	private int color;
	private bool gameOverTriggered = false;

	private void PlayAnim()
	{
		AnimatedSprite2D _anim = GetNode<AnimatedSprite2D>("EnemySprite2D");

		if (Speed < 0)
			_anim.FlipH = true;
		
		if (color == 1)
			_anim.Play("white");
		else if (color == 0)
			_anim.Play("black");
		else 
			_anim.Play("death");
	}

	private void Death()
	{
		EmitSignal(SignalName.Die);

		color = 2;
		CollisionShape2D coll = GetNode<CollisionShape2D>("CollisionShape2D");
		coll.Disabled = true;

		Vector2 falling = new Vector2(0, -6 * Falling_speed);
		Velocity = falling;
		MoveAndSlide();

		falling = new Vector2(0, Falling_speed);
		Velocity = falling;
	}

    public override void _Ready()
    {
        Vector2 viewportSize = GetViewportRect().Size / 2;

		Random rnd = new Random();
		color = rnd.Next(2);
		Vector2 movement = new Vector2(Speed, 0);
		Velocity = movement;

    }


	public override void _PhysicsProcess(double delta)
	{
		if (gameOverTriggered)
			return;

		PlayAnim();
		MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			Mj Player = collision.GetCollider() as Mj;

			if (Player == null)
				continue; 

			if (Player.color && color == 1) 
				//QueueFree();
				Death();
			else if (!Player.color && color == 0)
				//QueueFree();
				Death();
			else
			{
				gameOverTriggered = true;
				EmitSignal(SignalName.GameOver);
				return;
			}
		}
	}
}
