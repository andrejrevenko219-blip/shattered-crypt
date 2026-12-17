
using Godot;

public partial class Boss : CharacterBody2D
{
	[Export] public int MaxHealth = 500;

	private int health;
	private int currentPhase = 1;
	private bool isTransitioning = false;
	private float transitionTimer = 0f;
	private bool isDead = false;
	private Label victoryLabel;
	private CharacterBody2D player;
	private Sprite2D bossSprite;
	private AnimatedSprite2D bossAnimatedSprite;
	private Area2D bossHitbox;
	// Godot нумерует кадры с нуля. Контакт приходится на кадры 38 и 39 листа.
	private const int HitStart = 37;
	private const int HitEnd = 38;
	private bool playerHitThisAttack = false;
	private float attackDirection = 1f;
	// Параметры комбо
	private int currentComboHit = 0;
	private const int ComboHitCount = 5;
	private bool lastAttackWasCombo = false;
	[Export] public bool TestCombo = false;
	[Export(PropertyHint.Range, "0,1,0.05")]
	public float ComboChance = 0.35f;
	[Export] public int NormalAttackDamage = 30;
	[Export] public int ComboAttackDamage = 30;
	[Export] public int ComboFinalHitDamage = 50;

	private enum BossState
{
	Chasing,
	Attacking,
	Combo,
	Recovering,
	Charging,
	Transitioning,
	Flying,
	Diving
}

private BossState currentState = BossState.Chasing;
[Export] public float Gravity = 1200f;
[Export] public float MoveSpeed = 100f;
[Export] public float SecondPhaseMoveSpeed = 140f;
[Export] public float ComboMoveSpeed = 80f;
[Export] public float DetectionRange = 800f;
[Export] public float StopDistance = 180f;

[Export] public float AttackRange = 220f;
[Export] public float AttackCooldown = 2f;
[Export] public float SecondPhaseAttackCooldown = 1.5f;
[Export] public float AttackDuration = 0.3f;


private float attackTimer = 0f;

private float attackCooldownTimer = 0f;

	public override void _Ready()
	{
		health = MaxHealth;
		player = GetNode<CharacterBody2D>("../Player");
		GD.Print("Босс нашёл игрока: " + player.Name);
		GD.Print("Босс появился! HP: " + health);
		bossSprite = GetNode<Sprite2D>("Sprite2D");
		bossAnimatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		bossAnimatedSprite.AnimationFinished += OnBossAnimationFinished;
		bossAnimatedSprite.FrameChanged += OnBossFrameChanged;
		bossHitbox = GetNode<Area2D>("BossHitbox");
		bossHitbox.Monitoring = false;
		bossHitbox.BodyEntered += OnBossHit;
		victoryLabel = GetNode<Label>("../HUD/VictoryLabel");
		victoryLabel.Hide();
	}	
	

private bool IsAttackPlaying =>
	!isDead && !isTransitioning &&
	(currentState == BossState.Attacking ||
	 currentState == BossState.Combo) &&
	bossAnimatedSprite.Animation == "attack" &&
	bossAnimatedSprite.IsPlaying();

private bool InHitWindow =>
	IsAttackPlaying && bossAnimatedSprite.Frame >= HitStart &&
	bossAnimatedSprite.Frame <= HitEnd;
	private int GetAttackDamage()
{
	if (currentState == BossState.Combo)
	{
		if (currentComboHit == ComboHitCount)
		{
			return ComboFinalHitDamage;
		}

		return ComboAttackDamage;
	}

	return NormalAttackDamage;
}

private void OnBossHit(Node2D body)
{
	if (body != player || body is not Player knight || knight.IsDead ||
		playerHitThisAttack || !InHitWindow)
		return;

	playerHitThisAttack = true;
	knight.TakeDamage(GetAttackDamage());
}

private void CheckAttackContact()
{
	// Игрок мог оказаться в области ещё до начала активного кадра.
	if (InHitWindow && !playerHitThisAttack && bossHitbox.Monitoring &&
		bossHitbox.OverlapsBody(player))
		OnBossHit(player);
}

public override void _PhysicsProcess(double delta)
{
	if (Engine.GetPhysicsFrames() % 60 == 0)
{
	float distanceToPlayer =
		Mathf.Abs(player.GlobalPosition.X - GlobalPosition.X);

	GD.Print(
		"СОСТОЯНИЕ: " + currentState +
		" | Фаза: " + currentPhase +
		" | Переход: " + isTransitioning +
		" | Мёртв: " + isDead +
		" | Дистанция: " + distanceToPlayer +
		" | Радиус: " + DetectionRange
	);
}
	
if (isTransitioning)
{
	transitionTimer -= (float)delta;

	if (transitionTimer <= 0f)
	{
		transitionTimer = 0f;
		isTransitioning = false;
		currentPhase = 2;

		GD.Print("ВТОРАЯ ФАЗА! Пепельный Дьякон Великого");
		GD.Print("Скорость второй фазы: " + SecondPhaseMoveSpeed);
	}
	return;
}

if (isDead)
{
	Velocity = Vector2.Zero;
	attackTimer = 0f;

	bossHitbox.SetDeferred(
		Area2D.PropertyName.Monitoring,
		false
	);

	return;
}

	
if (player is Player knight && knight.IsDead)
{
	Velocity = new Vector2(0f, Velocity.Y);
	attackTimer = 0f;
	attackCooldownTimer = 0f;

	bossHitbox.SetDeferred(
		Area2D.PropertyName.Monitoring,
		false
	);

	return;
}

	Vector2 velocity = Velocity;
	
attackTimer = Mathf.Max(0f, attackTimer - (float)delta);

CheckAttackContact();

float distance = player.GlobalPosition.X - GlobalPosition.X;

float hitDirection =
	(currentState == BossState.Attacking ||
	 currentState == BossState.Combo)
	? attackDirection
	: (distance < 0f ? -1f : 1f);

bossHitbox.Position = new Vector2(
	297f * hitDirection,
	-150f
);


attackCooldownTimer = Mathf.Max(
	0f,
	attackCooldownTimer - (float)delta
);
if (currentState == BossState.Recovering &&
	attackCooldownTimer <= 0f)
{
	currentState = BossState.Chasing;

	GD.Print("Босс завершил восстановление.");
}

TryStartAttack(distance);
	
	
	


if (distance < 0f)
{
	bossSprite.FlipH = true;
}
else if (distance > 0f)
{
	bossSprite.FlipH = false;
}


if (currentState == BossState.Chasing
	&& Mathf.Abs(distance) > StopDistance
	&& Mathf.Abs(distance) <= DetectionRange)
{
	float currentSpeed = currentPhase == 2
		? SecondPhaseMoveSpeed
		: MoveSpeed;

	velocity.X = Mathf.Sign(distance) * currentSpeed;
}
else if (currentState == BossState.Combo
	&& IsAttackPlaying
	&& bossAnimatedSprite.Frame >= 15
	&& bossAnimatedSprite.Frame <= 30
	&& distance * attackDirection > StopDistance)
{
	velocity.X = attackDirection * ComboMoveSpeed;
}
else
{
	velocity.X = 0f;
}





	if (!IsOnFloor())
	{
		velocity.Y += Gravity * (float)delta;
	}
Velocity = velocity;
MoveAndSlide();
	
	
	if (bossAnimatedSprite.Animation == "attack" &&
	bossAnimatedSprite.IsPlaying())
{
	return;
}

if (Mathf.Abs(Velocity.X) > 1f)
{
	bossAnimatedSprite.FlipH = Velocity.X < 0f;
	bossAnimatedSprite.Play("walk");
}
else
{
	bossAnimatedSprite.Stop();
	bossAnimatedSprite.Frame = 0;
}
	
}
private void TryStartAttack(float distance)
{
	if (currentState != BossState.Chasing ||
		attackCooldownTimer > 0f)
	{
		return;
	}

	float absoluteDistance = Mathf.Abs(distance);

	if (absoluteDistance <= AttackRange)
	{
		if (TestCombo ||
			(!lastAttackWasCombo && GD.Randf() < ComboChance))
		{
			lastAttackWasCombo = true;
			StartComboAttack(distance);
		}
		else
		{
			lastAttackWasCombo = false;
			StartNormalAttack(distance);
		}
	}
}
private void StartNormalAttack(float distance)
{
	currentState = BossState.Attacking;

	PlayAttackStrike(distance);
}

private void StartComboAttack(float distance)
{
	currentState = BossState.Combo;
	currentComboHit = 1;

	PlayAttackStrike(distance);

	GD.Print("Начало комбо TALON");
}

private void PlayAttackStrike(float distance)
{
	attackDirection = distance < 0f ? -1f : 1f;

	attackTimer = AttackDuration;
	playerHitThisAttack = false;

	bossAnimatedSprite.FlipH = attackDirection < 0f;

	bossHitbox.Position = new Vector2(
		297f * attackDirection,
		-150f
	);

	bossAnimatedSprite.Stop();
	bossAnimatedSprite.Play("attack");

	bossHitbox.SetDeferred(
		Area2D.PropertyName.Monitoring,
		true
	);
}

private void UpdatePhase()
{
	GD.Print("Проверка фаз. HP: " + health + ", фаза: " + currentPhase);
	if (currentPhase == 1)
	
{
	GD.Print("Проверка: isTransitioning = " + isTransitioning);

	if (health <= MaxHealth / 2 && !isTransitioning)
	{
		isTransitioning = true;
		bossHitbox.SetDeferred(Area2D.PropertyName.Monitoring, false);
		transitionTimer = 3.2f;
		GD.Print("НАЧАЛО ПЕРЕХОДА ВО ВТОРУЮ ФАЗУ!");
	}
}
	else if (currentPhase == 2)
	{
		// Вторая фаза Дьякона
	}
	else if (currentPhase == 3)
	{
		// Третья фаза — TALON
	}
}



public void TakeDamage(int damage)
{
	if (isDead)
		return;

	health = Mathf.Max(0, health - damage);
	UpdatePhase();

	GD.Print("Босс получил " + damage + " урона!");
	GD.Print("Здоровье босса: " + health);

	if (health <= 0)
	{
		isDead = true;
		victoryLabel.Show();
		if (player is Player knight)
		{
		knight.Win();
		}
		GD.Print("Босс побеждён!");
	}
}
private void OnBossAnimationFinished()
{
	if (isDead || isTransitioning ||
		player is not Player knight || knight.IsDead)
	{
		return;
	}

	if (bossAnimatedSprite.Animation != "attack")
	{
		return;
	}

	if (currentState == BossState.Combo)
	{
		if (currentComboHit < ComboHitCount)
		{
			currentComboHit++;

			float distance =
				player.GlobalPosition.X - GlobalPosition.X;

			PlayAttackStrike(distance);

			GD.Print("Удар комбо: " + currentComboHit);

			return;
		}

		GD.Print("Комбо завершено");
		currentComboHit = 0;
	}
	else if (currentState != BossState.Attacking)
	{
		return;
	}

	bossHitbox.SetDeferred(
		Area2D.PropertyName.Monitoring,
		false
	);

	currentState = BossState.Recovering;

	attackCooldownTimer = currentPhase == 2
		? SecondPhaseAttackCooldown
		: AttackCooldown;

	GD.Print("Босс начал восстановление.");
	
}
private void OnBossFrameChanged()
{
	CheckAttackContact();
}
}
