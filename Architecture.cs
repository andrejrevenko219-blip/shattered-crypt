
using Godot;

public partial class Architecture : Node2D
{
	public override void _Ready()
	{
		PackedScene moduleScene =
			GD.Load<PackedScene>("res://arch_module.tscn");

		for (int i = 0; i < 20; i++)
		{
			float x = -10000f + i * 1000f;

			if (x == 0f)
				continue;

			Node2D module = moduleScene.Instantiate<Node2D>();

			module.Position = new Vector2(x, 0f);

			AddChild(module);
		}
	}
}
