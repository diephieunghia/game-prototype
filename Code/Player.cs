using Godot;
using System;
using System.ComponentModel.Design;

public partial class Player : CharacterBody2D
{
	[Export] public float speed=10;
		
	[ExportGroup("Bullet")]
    [Export] Node2D SpawnRoot;
    [Export] public PackedScene bulletScene;
    [Export] float smoothRotation = 10f;
    [Export] float fire_rate = 2;
	[Export] PackedScene[] Gun;
	int currentWeaponIndex = 1;

    float time_until_fire = 0;
	Vector2 spawnPos;
	Node2D Spawn;

	Node2D[] EquipedGun;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		EquipedGun = new Godot.Node2D[Gun.Length];
		for (int i = 0; i < Gun.Length; i++)
		{
			EquipedGun[i] = Gun[i].Instantiate<Node2D>();
			GD.Print(EquipedGun[i].Name);
        }
        //Get Spawn Child Node
        Spawn = SpawnRoot.GetChild(0) as Node2D;
		spawnPos = Spawn.GlobalPosition;
		Spawn.AddChild(EquipedGun[0]);
		
	}
    public override void _Process(double delta)
    {
		float targetAngle = SpawnRoot.GetAngleTo(GetGlobalMousePosition());
        SpawnRoot.Rotation += targetAngle * (float)delta * smoothRotation;		
		spawnPos=Spawn.GlobalPosition;
        QueueRedraw();
		//Shoot
		if (Input.IsActionJustPressed("shoot") && time_until_fire > fire_rate)
		{
			Shoot();
			time_until_fire = 0;
			GD.Print("Shoot, time_until_fire: "+time_until_fire+" fire_rate: "+fire_rate);
		}
		else
		{ 
			time_until_fire += (float)delta;
			
		}
		//Change Weapon
		if (Input.IsKeyPressed(Key.Key1))
		{
			ChangeWeapon(0);
		}
		else if (Input.IsKeyPressed(Key.Key2))
			{ ChangeWeapon(1); }
		else if ( Input.IsKeyPressed(Key.Key3))
			{ ChangeWeapon(2); }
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
	void ChangeWeapon(int weaponIndex)
	{
		if (weaponIndex == currentWeaponIndex) return;
		else
		{

		}
	}
	void Shoot() {
		Bullet bullet = bulletScene.Instantiate<Bullet>();

		bullet.Position = spawnPos;
		bullet.Direction = (GetGlobalMousePosition() - spawnPos).Normalized();
        GetTree().Root.AddChild(bullet);
    }
    public override void _Draw()
    {
        DrawLine(new Vector2(0,0), ToLocal(GetGlobalMousePosition()), Colors.Yellow, 2.0f);
    }
	//Function for change weapon
	void ChangeWeapon()
	{

	}
}
