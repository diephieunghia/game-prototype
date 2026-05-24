using Godot;
using System;

public partial class Level : Node
{
	[Export] Sprite2D crosshair;
	[Export] float scale = 1;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        
    }
    
}
