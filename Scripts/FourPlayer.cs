using Godot;
using System;

public partial class FourPlayer : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Text = "4-Player";
		Pressed += ButtonPressed;
		GrabFocus();
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void ButtonPressed()
	{
		GameManager gameManager = GetNode<GameManager>("/root/GameManager");

		gameManager.SelectedGameMode = GameMode.FourPlayer;

		GD.Print("Button pressed: " + Text);
		GD.Print("Game Mode: " + gameManager.SelectedGameMode);

		GetTree().ChangeSceneToFile("res://Scenes/4_player_split_screen.tscn");
	}
}
