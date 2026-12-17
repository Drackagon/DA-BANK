using Godot;
using System;

public partial class GameUI : Control
{
	
	[Export] public Label Balance;
	[Export] public ProgressBar Progress;
	[Export] public Label TimerLabel;
	[Export] public Timer TimerNode;
	[Export] public Label Goal;
	
	public int GoalInt = 2000;
	
	public GameManager _gameManager;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameManager = GetNode<GameManager>("/root/GameManager");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Balance.Text = "Balance: $" + _gameManager._player.balance;
		Progress.Value = _gameManager._player.balance;
		
		double timeRemaining = TimerNode.TimeLeft;

		int minutes = (int)(timeRemaining / 60);
		int seconds = (int)(timeRemaining % 60);

		TimerLabel.Text = $"Time: {minutes:00}:{seconds:00}";

		if (timeRemaining <= 0 && Progress.Value < GoalInt)
		{
			GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
			GD.Print("Game Over");
		}
		else if (Progress.Value >= GoalInt && timeRemaining > 0)
		{
			if (_gameManager.SelectedGameMode == GameMode.TwoPlayer)
			{
				GetTree().ChangeSceneToFile("res://Scenes/2_player_split_screen2.tscn");
			}
			else if (_gameManager.SelectedGameMode == GameMode.FourPlayer)
			{
				GetTree().ChangeSceneToFile("res://Scenes/4_player_split_screen2.tscn");
			}

			GD.Print("Goal Reached!");
		}
	}
}
