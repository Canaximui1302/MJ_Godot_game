using Godot;
using System;

public partial class Bird : CharacterBody2D
{
	public const float Speed = 300.0f;

    public override void _Ready()
    {
        Vector2 movement = new Vector2(0, Speed);
		Velocity = movement;
    }

	public override void _PhysicsProcess(double delta)
	{

		AnimatedSprite2D _anim = GetNode<AnimatedSprite2D>("BirdSprite2D");
		_anim.Play("fly");
		MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			if (collision.GetCollider() is Mj)
				GetTree().Quit();
			else 
				continue;
			
			
		}
	}
}
