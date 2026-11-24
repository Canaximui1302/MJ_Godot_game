using Godot;
using System;

public partial class Bird : CharacterBody2D
{
	[Signal]
	public delegate void GameOverEventHandler();
	public const float Speed = 300.0f;
	private bool dead = false;

    public override void _Ready()
    {
        Vector2 movement = new Vector2(0, Speed);
		Velocity = movement;
    }

	public override async void _PhysicsProcess(double delta)
	{

		if(dead) 
			return;

		AnimatedSprite2D _anim = GetNode<AnimatedSprite2D>("BirdSprite2D");
		_anim.Play("fly");
		MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			if (collision.GetCollider() is Mj)
			{
				dead = true;
				GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
				EmitSignal(SignalName.GameOver);
				return;
			}
			else 
				continue;
			
			
		}

		if (this.Position.Y + 40 > 568)
		{
			dead = true;
			CollisionShape2D coll = GetNode<CollisionShape2D>("CollisionShape2D");
			coll.Disabled = true;
			Velocity = new Vector2(0, 0);
			_anim.Play("explosion");
			await ToSignal(_anim, AnimatedSprite2D.SignalName.AnimationFinished);
			QueueFree();
		}
	}
}
