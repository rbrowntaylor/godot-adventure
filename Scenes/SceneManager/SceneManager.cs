using Godot;
using System;

public partial class SceneManager : Node2D
{
	private static Vector2 _playerSpawnPosition;
	public static Vector2 PlayerSpawnPosition
	{
		get
		{
			return _playerSpawnPosition;
		}
		set
		{
			_playerSpawnPosition = value;
		}
	}

	private static int _playerHp = 3;
	public static int PlayerHp
	{
		get
		{
			return _playerHp;
		}
		set
		{
			_playerHp = value;
		}
	}

	public static string[] OpenedChests = [];

	public static string[] KilledEnemies = [];

	public static int EnemiesLeft = 22;

	public static bool isDungeon1Opened = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
