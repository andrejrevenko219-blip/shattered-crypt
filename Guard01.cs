
using Godot;

public partial class Guard01 : CharacterBody2D
{
	[Export] public int MaxHealth = 100;

	private int health;
	private float startX;
	private int patrolDirection = 1;
	[Export] public float Gravity = 1200f;
	[Export] public float MoveSpeed = 100f;
	[Export] public float PatrolDistance = 300f;


	public override void _Ready()
	{
		health = MaxHealth;
		startX = GlobalPosition.X;
	}
	

public override void _PhysicsProcess(double delta)
{
	Vector2 velocity = Velocity;

	if (!IsOnFloor())
	{
		velocity.Y += Gravity * (float)delta;
	}

	if (GlobalPosition.X >= startX + PatrolDistance)
	{
		patrolDirection = -1;
	}
	else if (GlobalPosition.X <= startX - PatrolDistance)
	{
		patrolDirection = 1;
	}

	velocity.X = patrolDirection * MoveSpeed;

	Velocity = velocity;
	MoveAndSlide();
}



	public void TakeDamage(int damage)
	{
		health = Mathf.Max(0, health - damage);

		GD.Print("Страж получил " + damage + " урона!");
		GD.Print("Здоровье стража: " + health);

		if (health <= 0)
		{
			GD.Print("Страж погиб!");
			QueueFree();
		}
	}
}
