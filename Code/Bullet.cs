using Godot;
using System;

public partial class Bullet : Area2D
{
	[Export] public float bulletSpeed = 100f;
	public Vector2 Direction = Vector2.Right;
	[Export] float elapsedTime = 4f;
	float count = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Position += Direction * bulletSpeed * (float)delta;
		count += (float)delta;
		if (count > elapsedTime)
		{
			QueueFree();
			count = 0;
		}
	}
	private void OnVisibleOnScreenNotifier2DScreenExited() => QueueFree();


}
