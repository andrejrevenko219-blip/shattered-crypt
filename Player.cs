
using Godot;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 300f;
	[Export] public float JumpVelocity = -600f;
	[Export] public float Gravity = 1200f;
[Export] public float DashSpeed = 950f;
[Export] public float DashDuration = 0.18f;
[Export] public float DashCooldown = 0.7f;
[Export] public int AttackDamage = 25;

[Export] public int MaxHealth = 100;
[Export] public bool IsInvincible = true;

private int health;
private ProgressBar healthBar;
private bool isDead = false;
private bool hasWon = false;
private Label deathLabel;


public bool IsDead
{
	get { return isDead; }
}



private float dashTimer = 0f;
private float dashCooldownTimer = 0f;
private int facingDirection = 1;
private bool wasShiftPressed = false;
private AnimatedSprite2D animatedSprite;

[Export] public float AttackDuration = 0.3f;
[Export] public float AttackCooldown = 0.5f;

private float attackTimer = 0f;
private float attackCooldownTimer = 0f;
private HashSet<Node2D> hitEnemies = new();

private Area2D swordHitbox;

	public override void _Ready()
	{
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		swordHitbox = GetNode<Area2D>("SwordHitbox");
		swordHitbox.BodyEntered += OnSwordHit;
		swordHitbox.Monitoring = false;
		GD.Print("Player успешно запущен!");
		health = MaxHealth;
		healthBar = GetNode<ProgressBar>("../HUD/PlayerHealthBar");

		healthBar.MaxValue = MaxHealth;
		healthBar.Value = health;
		GD.Print("Здоровье рыцаря: " + health);
		deathLabel = GetNode<Label>("../HUD/DeathLabel");
		deathLabel.Hide();
		}
		

public void TakeDamage(int damage)
{
	GD.Print("РЫЦАРЬ: вызван TakeDamage, урон = " + damage);
	if (IsInvincible || isDead)
		return;
		if (dashTimer > 0f)
{
	float dashElapsed = DashDuration - dashTimer;

	if (dashElapsed >= 0.05f &&
		dashElapsed <= DashDuration - 0.07f)
	{
		GD.Print("Рыцарь уклонился благодаря i-frames!");
		return;
	}
}

	health = Mathf.Max(0, health - damage);
	healthBar.Value = health;

	GD.Print("Рыцарь получил " + damage + " урона!");
	GD.Print("Осталось здоровья: " + health);

	if (health <= 0)
	{
		isDead = true;
		deathLabel.Show();
		Velocity = Vector2.Zero;

		GD.Print("Рыцарь погиб!");
	}
}


private void OnSwordHit(Node2D body)
{
	if (attackTimer <= 0f)
		return;
 // Проверяем, не получал ли враг урон от этого удара
	if (hitEnemies.Contains(body))
		return;

	if (body is TestEnemy enemy)
	{
		hitEnemies.Add(body);
		enemy.TakeDamage(AttackDamage);
	}
	
if (body is Boss boss)
{
	boss.TakeDamage(AttackDamage);
}

if (body is Guard01 guard)
{
	guard.TakeDamage(AttackDamage);
}


}
	

	public override void _PhysicsProcess(double delta)
	{
		

if (isDead || hasWon)
{
	Velocity = Vector2.Zero;

	if (Input.IsKeyPressed(Key.R))
	{
		GetTree().ReloadCurrentScene();
		return;
	}

	return;
}





		Vector2 velocity = Velocity;
		
float dt = (float)delta;


attackTimer = Mathf.Max(0f, attackTimer - dt);
attackCooldownTimer = Mathf.Max(0f, attackCooldownTimer - dt);

// Проверяем нажатие левой кнопки мыши
if (Input.IsMouseButtonPressed(MouseButton.Left)
	&& attackCooldownTimer <= 0f
	&& dashTimer <= 0f)
{
	attackTimer = AttackDuration;
	attackCooldownTimer = AttackCooldown;
	hitEnemies.Clear();
	animatedSprite.Play("attack");

	GD.Print("Рыцарь атакует!");
}

// Включаем зону меча только во время атаки
swordHitbox.Monitoring = attackTimer > 0f;



// Обновляем таймеры рывка	
dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - dt);
dashTimer = Mathf.Max(0f, dashTimer - dt);

// Определяем направление движения
int direction = 0;

if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left))
	direction--;

if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right))
	direction++;

if (direction != 0)
	facingDirection = direction;
	
 // Перемещаем зону удара в сторону взгляда
 swordHitbox.Position = new Vector2(
	 115f * facingDirection,
	 -180f
 );


// Проверяем новое нажатие Shift
bool shiftPressed = Input.IsKeyPressed(Key.Shift);

if (shiftPressed && !wasShiftPressed && dashCooldownTimer <= 0f)
{
	dashTimer = DashDuration;
	dashCooldownTimer = DashCooldown;
}

wasShiftPressed = shiftPressed;

// Выполняем рывок

if (dashTimer > 0f)
{
	// Включаем анимацию рывка
	if (animatedSprite.Animation != "dash")
	{
		animatedSprite.Play("dash");
	}

	// Разворачиваем персонажа
	animatedSprite.FlipH = facingDirection < 0;
	

	// Выполняем рывок
	velocity.X = facingDirection * DashSpeed;
	velocity.Y = 0f;

	Velocity = velocity;
	MoveAndSlide();
	return;
}




		// Гравитация
		if (!IsOnFloor())
		{
			velocity.Y += Gravity * (float)delta;
		}

		
		velocity.X = direction * Speed;
		
		
		

if (attackTimer > 0f)
{
	// Во время атаки сохраняем позу удара
	if (animatedSprite.Animation != "attack")
	{
		animatedSprite.Play("attack");
	}
}
else if (direction != 0)
{
	// Разворачиваем рыцаря в сторону движения
	animatedSprite.FlipH = direction < 0;

	// Воспроизводим ходьбу
	if (animatedSprite.Animation != "run last" ||
		!animatedSprite.IsPlaying())
	{
		animatedSprite.Play("run last");
	}
}
else
{
	// Рыцарь стоит на месте
	animatedSprite.Stop();

	if (animatedSprite.Animation != "run last")
	{
		animatedSprite.Animation = "run last";
	}

	animatedSprite.Frame = 0;
}


		// Прыжок с пробела
		if (Input.IsKeyLabelPressed(Key.Space) && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	
public void Win()
{
	hasWon = true;
	Velocity = Vector2.Zero;
}

}
