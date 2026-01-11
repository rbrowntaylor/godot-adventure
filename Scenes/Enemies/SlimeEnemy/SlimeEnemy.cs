using System.Linq;
using Godot;
using GodotAdventure.Abstracts;

public partial class SlimeEnemy : KillableCharacter
{

    [Export]
    private int _movementSpeed = 30;
    [Export]
    private float _acceleration = 5;
    [Export]
    private int _hp = 2;
    [Export]
    private string _enemyName;

    private AnimatedSprite2D _hpBar;

    public int Hp
    {
        get
        {
            return _hp;
        }
        set
        {
            _hp = value;
        }
    }

    private Node2D target;

    public override void _Ready()
    {
        _hpBar = GetNode<AnimatedSprite2D>("HealthBar");

        // Don't spawn if already killed
        if (SceneManager.KilledEnemies.Contains(_enemyName))
		{
			GetNode<AnimatedSprite2D>("AnimatedSprite2D").Visible = false;
            GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
		}
    }


    public override void _PhysicsProcess(double delta)
    {
        if (Hp <= 0)
            return;

        ChaseTarget();
        MoveAndSlide();
    }

    private void _OnPlayerDetectArea2DBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            target = body;
        }
    }

    private void ChaseTarget()
    {
        if (target != null)
        {
            Vector2 distanceToPlayer = target.GlobalPosition - GlobalPosition;
            Vector2 directionNormal = distanceToPlayer.Normalized();

            // Velocity = directionNormal * _movementSpeed;
            Velocity = Velocity.MoveToward(directionNormal * _movementSpeed, _acceleration);
            Animate();
        }
    }

    private void Animate()
    {
        Vector2 normalVelocity = Velocity.Normalized();

        if (normalVelocity.X > .707)
        {
            GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("move_right");
        }
        else if (normalVelocity.X < -.707)
        {
            GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("move_left");
        }
        else if (normalVelocity.Y > .707)
        {
            GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("move_down");
        }
        else if (normalVelocity.Y < -.707)
        {
            GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("move_up");
        }
    }

    public override void TakeDamage()
    {
        Hp -= 1;

        PlayDamageSFX();

        _hpBar.Visible = true;

        UpdateHPBar();

        if (Hp <= 0)
        {
            Die();
            return;
        }

        Modulate = new Color(100, 1, 1);

        GetTree().CreateTimer(0.2).Timeout += () =>
        {
            Modulate = new Color(1, 1, 1);
        };
    }

    public override void Die()
    {
        GetNode<GpuParticles2D>("GPUParticles2D").Emitting = true;
        GetNode<AnimatedSprite2D>("AnimatedSprite2D").Visible = false;
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);

        SceneManager.KilledEnemies = SceneManager.KilledEnemies.Append(_enemyName).ToArray();

        GetTree().CreateTimer(1).Timeout += () =>
        {
            QueueFree();
        };
    }

    public override void Attack()
    {
        throw new System.NotImplementedException();
   }

    public override void UpdateHPBar()
    {
        if (_hp == 1)
			_hpBar.Play("half_hp");
		else
			_hpBar.Play("no_hp");
    }
}

