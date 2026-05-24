using Godot;
using System;

public partial class SpawnBullet : Node2D
{
	[Export] Node2D Child_Position;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public Vector2 _SpawnBullet()
	{
		return Child_Position.Position;
	}
}
