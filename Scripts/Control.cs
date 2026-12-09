using Godot;
using System;

public partial class Control : Godot.Control
{
    
	public ProgressBar _progressBar;
	public GameManager _gamemanager;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_progressBar = GetNode<ProgressBar>("ProgressBar");
		_gamemanager = GetNode<GameManager>("/root/GameManager");

		_progressBar.MaxValue = 2000;
		_progressBar.MinValue = 1000;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_progressBar.Value = _gamemanager._player.balance;
	}
}
