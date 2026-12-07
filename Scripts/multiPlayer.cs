using Godot;
using System;

public partial class multiPlayer : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Text = "Multi-Player";
		Pressed += ButtonPressed;
		GrabFocus();
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void ButtonPressed()
	{
		GD.Print("Button pressed: " + Text);
<<<<<<< HEAD
		GetTree().ChangeSceneToFile("res://Scenes/map.tscn");
=======
		GetTree().ChangeSceneToFile("res://Scenes/4_player_split_screen.tscn");
>>>>>>> e7631e1c44bb5ec12fd2fc2131252429a3fb4f70
	}
}
