using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public int variable_test = 0;
	[Export] public float speed=10;
	[Export] public PackedScene bulletScene;
	[Export] Node2D muzzle;
	[Export] float smoothRotation = 10f;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{

	}
    public override void _Process(double delta)
    {
		muzzle.LookAt(GetGlobalMousePosition());
    }
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
        Vector2 velocity = Velocity;
		Vector2 direction = Input.GetVector( "move_left", "move_right", "move_up", "move_down");
		if (direction != Vector2.Zero)
		{ 
			velocity = speed * direction;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, speed);
			velocity.Y = Mathf.MoveToward(Velocity.Y, 0, speed);
		}
		Velocity = velocity;
		MoveAndSlide();
    }
    public override void _UnhandledInput(InputEvent @event)
    {
		if (@event.IsActionPressed("shoot"))
		{
			Shoot();
		}

    }
	void Shoot() {
		Bullet bullet = bulletScene.Instantiate<Bullet>();
		GetTree().Root.AddChild(bullet);
		Vector2 spawnPos = muzzle.Position;
		bullet.GlobalPosition = spawnPos;
		bullet.Direction = (GetGlobalMousePosition() - spawnPos).Normalized();
	}
}
