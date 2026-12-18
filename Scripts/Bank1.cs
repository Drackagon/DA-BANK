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
			body.Position = new Vector2(3050.0f, 75.0f);
			players players = (players)body;
			_gamemanager._player.GetNode<Timer>("Timer").Start();
			_gamemanager._player.payCheck = 25;
			_gamemanager._player.pay += 1;
		}
	}

	public void EnterComputer(Node2D body)
	{
		if (body is players)
		{
			body.Position = new Vector2(2.0f, -17.0f);
			GD.Print("Player entered");
			
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
