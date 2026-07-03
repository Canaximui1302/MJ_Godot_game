	using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	public float Speed = 400.0f;

	private Texture2D Black;
    private Texture2D White;

	private int color;

	private void PlayAnim()
	{
		AnimatedSprite2D _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		if (Speed < 0)
			_anim.FlipH = true;
		
		if (color == 1)
			_anim.Play("white");
		else 
			_anim.Play("black");
	}

    public override void _Ready()
    {
        Vector2 viewportSize = GetViewportRect().Size / 2;

        // Position = new Vector2(0, viewportSize.Y);
		// Black = GD.Load<Texture2D>("res://src_black.png");
        // White = GD.Load<Texture2D>("res://src_white.png");
		Random rnd = new Random();
		color = rnd.Next(2);
		
		// GetNode<Sprite2D>("Sprite2D").Texture = color % 2 == 0 ? Black : White;

    }


	public override void _PhysicsProcess(double delta)
	{
		Vector2 movement = new Vector2(Speed, 0);

		Velocity = movement;

		PlayAnim();
		MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			Mj Player = collision.GetCollider() as Mj;

			if (Player == null)
				continue; 

			if (Player.color && color == 1)
				QueueFree();
			else if (!Player.color && color == 0)
				QueueFree();
			else 	
				GetTree().Quit();
		}
	}
}
