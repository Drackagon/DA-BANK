using Godot;
using System;
using DABank.Scripts;

public partial class gameManager : Node
{
	[Export]
	public players _players;
	
	public override void _Ready()
	{
		GD.Print("Game Manager Ready");
	}
}
