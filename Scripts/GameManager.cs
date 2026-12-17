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
        // Allows GameManager to process input while the game is paused.
        ProcessMode = ProcessModeEnum.Always;

        GD.Print("Game Manager Ready");
    }

    public override void _Process(double delta)
    {
        // Pause game
        if (Input.IsActionJustPressed("Pause") && !GetTree().Paused)
        {
            GetTree().Paused = true;
            GD.Print("Game Paused");
        }

        // Resume game
        if (Input.IsActionJustPressed("Resume") && GetTree().Paused)
        {
            GetTree().Paused = false;
            GD.Print("Game Resumed");
        }
    }
}