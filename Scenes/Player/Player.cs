using Godot;
using GodotAdventure.Abstracts;
using GodotAdventure.Interfaces;

public partial class Player : KillableCharacter
{
	[Export]
	public int MoveSpeed = 100;

	[Export]
	public float PushStrength = 1.0f;

	[Export]
    private float _acceleration = 30;

	private bool _canInteract = false;

	private AnimatedSprite2D _animatedSprite;
	private Area2D _interactableArea;
	private AnimatedSprite2D _hpBar;
	private Sprite2D _sword;
	private CanvasLayer _nerdStatsCanvas;
	private CanvasLayer _endScreenCanvas;

	private bool isAttacking = false;
	
	public struct PlayerMovement
	{
		public const string MoveUp = "move_up";
		public const string MoveDown = "move_down";
		public const string MoveLeft = "move_left";
		public const string MoveRight = "move_right";
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_interactableArea = GetNode<Area2D>("InteractArea2D");
		_hpBar = GetNode<AnimatedSprite2D>("%HpBar");
		_sword = GetNode<Sprite2D>("Sword");
		_nerdStatsCanvas = GetNode<CanvasLayer>("NerdStatsCanvas");
		_endScreenCanvas = GetNode<CanvasLayer>("EndScreenCanvas");

		UpdateTreasureLabel();
		UpdateSlimeLabel();
		UpdateHPBar();

		if (SceneManager.PlayerSpawnPosition != new Vector2(0,0))
		{
			Position = SceneManager.PlayerSpawnPosition;
		}

		// Performance Testing
		// Engine.MaxFps = 60;
	}

    public override void _Process(double delta)
    {
        _nerdStatsCanvas.GetNode<Label>("%FPSLabel").Text = Engine.GetFramesPerSecond().ToString();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (SceneManager.PlayerHp <= 0)
			return;

		if (!isAttacking)
			CheckPlayerMovement();

		CheckPlayerCollision();
		UpdateTreasureLabel();
		UpdateSlimeLabel();
		CheckGameEnd();
		
		if (Input.IsActionJustPressed("interact") && !_canInteract)
			Attack();

		MoveAndSlide();
	}

	public void _OnBodyEntered(Node2D body)
	{
		if (body.IsInGroup("interactable"))
		{
			_canInteract = true;

			if (body is IInteractable)
			{
				((IInteractable)body).ActiveInstanceId = body.GetInstanceId();
			}
		}
			
	}

	public void _OnBodyExited(Node2D body)
	{
		if (body.IsInGroup("interactable"))
		{
			_canInteract = false;

			if (body is IInteractable)
			{
				((IInteractable)body).ActiveInstanceId = 0;
			}
		}
	}

	public void _OnHitboxArea2DBodyEntered(Node2D body)
	{
		Vector2 distanceToPlayer = GlobalPosition - body.GlobalPosition;
		Vector2 knockbackDirection = distanceToPlayer.Normalized();

		float knockbackStrength = 300;

		Velocity += knockbackDirection * knockbackStrength;

		TakeDamage();
	}

	public override void TakeDamage()
	{
		SceneManager.PlayerHp -= 1;
		UpdateHPBar();

		if (SceneManager.PlayerHp <= 0)
			Die();

		PlayDamageSFX();

		Modulate = new Color(2, 2, 2);
		
		GetTree().CreateTimer(0.2).Timeout += () =>
		{
			Modulate = new Color(1, 1, 1);
		};
	}

	private void _OnSwordArea2DBodyEntered(CharacterBody2D body)
	{
		Vector2 distanceToEnemy = body.GlobalPosition - GlobalPosition;
		Vector2 knockbackDirection = distanceToEnemy.Normalized();

		float knockbackStrength = 150f;

		body.Velocity += knockbackDirection * knockbackStrength;

		((SlimeEnemy)body).TakeDamage();
	}

	private void _OnAttackDurationTimerTimeout()
	{
		isAttacking = false;
		_sword.Visible = false;
		_sword.GetNode<Area2D>("SwordArea2D").Monitoring = false;

		string playerAnimation = _animatedSprite.Animation;

		if (playerAnimation == "attack_right")
			_animatedSprite.Play("moveRight");
		else if (playerAnimation == "attack_left")
			_animatedSprite.Play("moveLeft");
		else if (playerAnimation == "attack_down")
			_animatedSprite.Play("moveDown");
		else if (playerAnimation == "attack_up")
			_animatedSprite.Play("moveUp");

		_sword.GetNode<Timer>("AttackDurationTimer").Stop();
	}

	private void _OnDeathTimerTimeout()
	{
		SceneManager.PlayerHp = 3;
		SceneManager.OpenedChests = [];
		SceneManager.KilledEnemies = [];
		SceneManager.EnemiesLeft = 22;

		// GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);

		// GetNode<Timer>("DeathTimer").Stop();
	}

	private void _OnRestartButtonPressed()
	{
		SceneManager.PlayerHp = 3;
		SceneManager.OpenedChests = [];
		SceneManager.KilledEnemies = [];
		SceneManager.EnemiesLeft = 22;

		Engine.TimeScale = 1;
		GetTree().ChangeSceneToFile("res://Scenes/GameScene/game_scene.tscn");
		GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
	}

	private void _OnQuitButtonPressed()
	{
		GetTree().Quit();
	}

	public override void Attack()
	{
		if (!_sword.GetNode<Timer>("AttackDurationTimer").IsStopped())
		{
			return;
		}

		_sword.GetNode<Timer>("AttackDurationTimer").Start();

		isAttacking = true;
		Velocity = new Vector2(0,0);
		_sword.Visible = true;
		_sword.GetNode<Area2D>("SwordArea2D").Monitoring = true;

		string playerAnimation = _animatedSprite.Animation;

		_sword.GetNode<AudioStreamPlayer2D>("SwingSFX").Play();

		if (playerAnimation == "moveRight")
		{
			_animatedSprite.Play("attack_right");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("attackRight");
		}	
		else if (playerAnimation == "moveLeft")
		{	
			_animatedSprite.Play("attack_left");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("attackLeft");
		}	
		else if (playerAnimation == "moveDown")
		{
			_animatedSprite.Play("attack_down");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("attackDown");
		}			
		else if (playerAnimation == "moveUp")
		{
			_animatedSprite.Play("attack_up");
			GetNode<AnimationPlayer>("AnimationPlayer").Play("attackUp");
		}		
	}

	public override void Die()
	{
		if (!GetNode<Timer>("DeathTimer").IsStopped())
			return;

		// GetNode<Timer>("DeathTimer").Start();
		_endScreenCanvas.Visible = true;
		Engine.TimeScale = 0.5f;
		_animatedSprite.Play("death");
	}

	public override void UpdateHPBar()
	{
		if (SceneManager.PlayerHp == 3)
			_hpBar.Play("3hp");
		else if (SceneManager.PlayerHp == 2)
			_hpBar.Play("2hp");
		else if (SceneManager.PlayerHp == 1)
			_hpBar.Play("1hp");
		else
			_hpBar.Play("0hp");
	}

	private void CheckPlayerMovement()
	{
		Vector2 moveVector = Input.GetVector(PlayerMovement.MoveLeft, PlayerMovement.MoveRight, PlayerMovement.MoveUp, PlayerMovement.MoveDown);

		Velocity = Velocity.MoveToward(moveVector * MoveSpeed, _acceleration);

		if (Velocity.Y > 0)
		{
			_animatedSprite.Play("moveDown");
			_interactableArea.Position = new Vector2(0,8);
		}
		else if (Velocity.Y < 0)
		{
			_animatedSprite.Play("moveUp");
			_interactableArea.Position = new Vector2(0,-4);
		}
		else if (Velocity.X > 0)
		{
			_animatedSprite.Play("moveRight");
			_interactableArea.Position = new Vector2(5,2);
		}
		else if (Velocity.X < 0)
		{
			_animatedSprite.Play("moveLeft");
			_interactableArea.Position = new Vector2(-5,2);
		}
		else
		{
			_animatedSprite.Stop();
		}
	}

	private void UpdateTreasureLabel()
	{
		GetNode<Label>("%TreasureLabel").Text = (7 - SceneManager.OpenedChests.Length).ToString();
	}

	private void UpdateSlimeLabel()
	{
		GetNode<Label>("%SlimeLabel").Text = (SceneManager.EnemiesLeft - SceneManager.KilledEnemies.Length).ToString();
	}

	private void CheckPlayerCollision()
	{
		KinematicCollision2D collision = GetLastSlideCollision();

		if (collision is not null)
		{
			var colliderNode = collision.GetCollider() as RigidBody2D;
			
			// Need to do a null check
			if (IsInstanceValid(colliderNode) && colliderNode.IsInGroup("pushable"))
			{
					Vector2 collisionNormal = collision.GetNormal();
					colliderNode.ApplyCentralForce(-collisionNormal * PushStrength);
			}
			
		}
	}

	private void CheckGameEnd()
	{
		if (SceneManager.KilledEnemies.Length >= 22 && SceneManager.OpenedChests.Length >= 7)
		{
			_endScreenCanvas.Visible = true;
			GetNode<Label>("%GameEndLabel").Text = "You Win!";
			Engine.TimeScale = 0.5f;
		}
	}
}
