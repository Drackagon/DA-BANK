using Godot;

public partial class PauseMenu : Control
{
    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;
    }

    public void ShowPauseMenu()
    {
        Visible = true;
    }

    public void HidePauseMenu()
    {
        Visible = false;
    }

    public void OnResumePressed()
    {
        Visible = false;
        GetTree().Paused = false;

        GD.Print("Game Resumed");
    }

    public void OnMainMenuPressed()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
    }
}