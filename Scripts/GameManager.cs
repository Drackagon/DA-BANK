using Godot;
using System;
using DABank.Scripts;


public enum GameMode
{
	TwoPlayer,
	FourPlayer
}

public partial class GameManager : Node
{
	[Export]
	public players _player;
	
	public GameMode SelectedGameMode;
	
	public override void _Ready()
	{
		GD.Print("Game Manager Ready");
	}
}
