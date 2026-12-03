using Godot;
using System;
using DABank.Scripts;

public partial class Bank2 : TileMapLayer
{
	// Called when the node enters the scene tree for the first time.

	private void EnterBank2(Node2D body)
	{
		if (body is players)
		{
			GD.Print("Player entered: Bank 2");
			body.Position = new Vector2(6700.0f, 0.0f);
			players players = (players)body;
			players.GetChild<Timer>(-1).Start();
			players.payCheck = 50;
			players.pay += 1;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
}
