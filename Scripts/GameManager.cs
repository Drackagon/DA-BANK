using Godot;
using System;
using DABank.Scripts;

public partial class GameManager : Node
{
	[Export]
	public players Players;
	
	public override void _Ready()
	{
		GD.Print("Game Manager Ready");
	}
}
