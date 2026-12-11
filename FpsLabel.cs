
using Godot;

public partial class FpsLabel : Label
{
	public override void _Process(double delta)
	{
		Text = "FPS: " + Engine.GetFramesPerSecond();
	}
}
