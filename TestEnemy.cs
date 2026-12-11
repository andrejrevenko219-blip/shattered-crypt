
using Godot;


public partial class TestEnemy : StaticBody2D
{
	[Export] public int MaxHealth = 100;

	private int health;

	public override void _Ready()
	{
		health = MaxHealth;
		GD.Print("Враг появился! HP: " + health);
	}

	public void TakeDamage(int damage)
	{
		health -= damage;

		GD.Print("Враг получил " + damage + " урона!");
		GD.Print("Осталось HP: " + health);

		if (health <= 0)
		{
			Die();
		}
	}

	private void Die()
	{
		GD.Print("Враг побеждён!");
		QueueFree();
	}
}
