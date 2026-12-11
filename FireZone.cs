
using Godot;

public partial class FireZone : Area2D
{
	[Export] public float Delay = 1f;
	[Export] public float Life = 0.45f;

	public bool Rain = false;
	private Polygon2D warningZone;
	private Polygon2D firePillar;

	public override void _Ready()
	{
		Monitoring = false;
		warningZone = GetNode<Polygon2D>("WarningZone");
		warningZone.Show();
		firePillar = GetNode<Polygon2D>("FirePillar");
		firePillar.Hide();
		BodyEntered += OnBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		if (Delay > 0f)
		{
			Delay -= dt;

			if (Delay > 0f)
				return;

			Monitoring = true;
			warningZone.Hide();
			firePillar.Show();
			GD.Print("Огненный столб активирован!");
		}

		Life -= dt;

		if (Life <= 0f)
		{
			QueueFree();
		}
	}	
private void OnBodyEntered(Node2D body)
{
	if (body is Player knight)
	{
		GD.Print("Рыцарь попал в огненный столб!");
	}
}

	
}
