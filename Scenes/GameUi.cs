using Godot;
using System;

public partial class GameUi : Control
{
    [Export] public Label TeamBalance;
    [Export] public ProgressBar TeamProgress;
    [Export] public Label TimerLabel;

    public override void _Ready()
    {
        UpdateBalance(1000);
        UpdateProgress(0);
        UpdateTimer(300);
    }

    public void UpdateBalance(int balance)
    {
        TeamBalance.Text = $"Team Balance: ${balance:N0}";
    }

    public void UpdateProgress(float progress)
    {
        TeamProgress.Value = progress;
    }

    public void UpdateTimer(double timeRemaining)
    {
        int totalSeconds = Math.Max(0, (int)Math.Ceiling(timeRemaining));

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        TimerLabel.Text = $"Time: {minutes:00}:{seconds:00}";
    }
}