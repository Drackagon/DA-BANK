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

    private PauseMenu _pauseMenu;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        GD.Print("Game Manager Ready");
    }

    public override void _Process(double delta)
    {
        // Pause
        if (Input.IsActionJustPressed("Pause") && !GetTree().Paused)
        {
            _pauseMenu = GetTree().CurrentScene
                .FindChild("PauseMenu", true, false) as PauseMenu;

            if (_pauseMenu != null)
            {
                _pauseMenu.ShowPauseMenu();
                GetTree().Paused = true;
                GD.Print("Game Paused");
            }
        }

        // Resume using keyboard/controller input
        if (Input.IsActionJustPressed("Resume") && GetTree().Paused)
        {
            if (_pauseMenu != null)
            {
                _pauseMenu.HidePauseMenu();
            }

            GetTree().Paused = false;
            GD.Print("Game Resumed");
        }
    }
}