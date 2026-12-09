using Godot;
using System;
using DABank.Scripts;

public partial class Bank1 : TileMapLayer
{
	public GameManager _gamemanager;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gamemanager = GetNode<GameManager>("/root/GameManager");
	}

	public void EnterBank(Node2D body)
	{
		if (body is players)
		{
			GD.Print("Player 1 entered");
			body.Position = new Vector2(3000.0f, 75.0f);
			players players = (players)body;
			players.GetChild<Timer>(-1).Start();
			players.pay += 1;
		}
	}
	
	public void EnterUpgrade(Node2D body)
	{
		if (body is players)
		{
				
		}
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_gamemanager._player.balance == 10000)
		{
			GetTree().ChangeSceneToFile("res://Scenes/map2.tscn");
		}
	}
}	
