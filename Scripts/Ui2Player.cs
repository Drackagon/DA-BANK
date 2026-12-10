using Godot;
using System;

public partial class Ui2Player : Godot.Control
{
    [Export] public ProgressBar _progressBar;
    [Export] public Label _timeLeft;
    [Export] public Timer _timer;

    public int _timeLeftMin;
    public int _timeLeftSec;
    
    public GameManager _gamemanager;
	
    public override void _Ready()
    { 
        _gamemanager = GetNode<GameManager>("/root/GameManager");
        _progressBar.MinValue = 1000;
        _progressBar.MaxValue = 2000;
        _timer.Start();
    }

    public override void _Process(double delta)
    {
        _timeLeftMin = (int)_timer.TimeLeft / 60;
        _timeLeftSec = (int)_timer.TimeLeft % 60;

        _progressBar.Value = _gamemanager._player.balance;
        _timeLeft.Text = "Time Left: " + _timeLeftMin.ToString("00") + ":" + _timeLeftSec.ToString("00");
        if (_timeLeftSec > _timeLeftMin)
        {
            GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
        }
    }
}