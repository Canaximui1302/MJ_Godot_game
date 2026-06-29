using Godot;
using System;

public partial class Mj : CharacterBody2D
{
	public const float Speed = 300.0f;

    public override void _Ready()
    {
        this.Position = GetViewportRect().Size / 2;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Input.IsKeyPressed(Key.Space))
            
    }


	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity; 

        // Reset horizontal velocity
        velocity.X = 0;

        // Handle input
        if (Input.IsKeyPressed(Key.Left))
            velocity.X -= Speed;
        if (Input.IsKeyPressed(Key.Right))
            velocity.X += Speed;

        // Apply the velocity to the CharacterBody2D
        Velocity = velocity;

        // Move with collision
        MoveAndSlide();

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			var collision = GetSlideCollision(i);
			Node colliderNode = collision.GetCollider() as Node;
			// if (collision != null)
			// GetTree().Quit();
        	GD.Print("Collided with: " + colliderNode.Name);
		}
    }
	
}
