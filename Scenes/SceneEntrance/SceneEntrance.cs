using Godot;
using System;

public partial class SceneEntrance : Area2D
{
	[Export]
	private string _nextScene;

	[Export]
	private Vector2 _playerSpawnPosition;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _OnBodyEntered(Node2D body)
	{
		if (body is Player)
		{
			SceneManager.PlayerSpawnPosition = _playerSpawnPosition;
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, _nextScene);
		}	
	}

	public void _OnBodyExited(Node2D body)
	{
	}
}
