using Godot;
using GodotAdventure.Interfaces;
using System;
using System.Linq;

public partial class TreasureChest : StaticBody2D, IInteractable
{
	[Export]
	private string _chestName;

	private ulong _activeInstanceId = 0;
	public ulong ActiveInstanceId
	{
		get { return _activeInstanceId; }
		set
		{
			_activeInstanceId = value;
		}
	}
	private bool _isActivated = false;
	private bool _isOpen = false;

    public override void _Ready()
    {
        if (SceneManager.OpenedChests.Contains(_chestName))
		{
			_isOpen = true;
			GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("open");
		}			
 	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("interact") && _activeInstanceId.Equals(GetInstanceId()) && !_isOpen)
		{
			OpenChest();
		}
	}

	public void OpenChest()
	{
		_isOpen = true;
		GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").Play();
		GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("open");
		GetNode<Sprite2D>("Sprite2D").Visible = true;
		GetNode<Timer>("Timer").Start();
		SceneManager.OpenedChests = SceneManager.OpenedChests.Append(_chestName).ToArray();
	}

	public void _OnTimerTimeout()
	{
		GetNode<Sprite2D>("Sprite2D").Visible = false;
	}
}
