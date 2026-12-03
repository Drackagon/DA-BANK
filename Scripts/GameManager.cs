using Godot;
using System;
using DABank.Scripts;

public partial class GameManager : Node
{
	[Export]
	public players _player;
	
	public override void _Ready()
	{
		GD.Print("Game Manager Ready");
	}
}
