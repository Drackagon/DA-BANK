using Godot;

public partial class SplitScreen : Node
{
    private SubViewport _subviewport1;
    private SubViewport _subviewport2;

    public override void _Ready()
    {
        _subviewport1 = GetNode<SubViewport>(
            "GridContainer/SubViewportContainer/SubViewport1");

        _subviewport2 = GetNode<SubViewport>(
            "GridContainer/SubViewportContainer2/SubViewport2");

        _subviewport2.World2D = _subviewport1.World2D;

        GD.Print("2-player split screen initialized!");
    }
}