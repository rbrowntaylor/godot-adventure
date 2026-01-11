using Godot;
using GodotAdventure.Interfaces;
using System;

public partial class Switch : StaticBody2D, IInteractable
{
	[Signal]
	public delegate void SwitchActivatedEventHandler();
	[Signal]
	public delegate void SwitchDeactivatedEventHandler();

	private AnimatedSprite2D _animatedSprite;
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

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("interact") && _activeInstanceId.Equals(GetInstanceId()))
		{
			GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").Play();
			if (!_isActivated)
				ActivateSwitch();
			else
				DeactivateSwitch();	
		}
	}

	public void ActivateSwitch()
	{
		_animatedSprite.Play("activated");
		EmitSignal(SignalName.SwitchActivated);
		_isActivated = true;
	}

	public void DeactivateSwitch()
	{
		_animatedSprite.Play("deactivated");
		EmitSignal(SignalName.SwitchDeactivated);
		_isActivated = false;
	}
}
