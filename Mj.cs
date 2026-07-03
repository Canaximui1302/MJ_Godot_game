using Godot;
using System;

public partial class Mj : CharacterBody2D
{
	public const float Speed = 300.0f;

    private Texture2D Black;
    private Texture2D White;
    public bool color = true;

    private AnimatedSprite2D _anim;

    private void PlayIdel()
    {
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        if (color)
            _anim.Play("idel1");
        else 
            _anim.Play("idel2");
    }

    private void PlayWalk()
    {
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        if (color)
            _anim.Play("walk1");
        else 
            _anim.Play("walk2");
    }

    public override void _Ready()
    {
        this.Position = GetViewportRect().Size / 2;
        Black = GD.Load<Texture2D>("res://test_mj8bit_src_noir.png");
        White = GD.Load<Texture2D>("res://test_mj8bit_src_blanc.png");
        // GetNode<Sprite2D>("Sprite2D").Texture = White;

        PlayIdel();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("change"))
        {
            color = !color;
            PlayIdel();
            
            GD.Print("color changed");
        }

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

        PlayWalk();
        // Move with collision
        MoveAndSlide();

		// for (int i = 0; i < GetSlideCollisionCount(); i++)
		// {
		// 	var collision = GetSlideCollision(i);
		// 	Node colliderNode = collision.GetCollider() as Node;
		// 	// if (collision != null)
		// 	// GetTree().Quit();
        // 	// GD.Print("Collided with: " + colliderNode.Name);
		// }
    }
	
}
