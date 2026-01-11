using Godot;
using System;

public partial class PuzzleButton : Area2D
{

	[Export]
	public bool IsSingleUse = false;

	[Signal]
	public delegate void PressedEventHandler();
	[Signal]
	public delegate void UnpressedEventHandler();

	private int _pressedBodyCount = 0;
	private AnimatedSprite2D _animatedSprite;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _OnBodyEntered(Node2D body)
	{
		if (body.IsInGroup("pushable") || body is Player)
		{
			_pressedBodyCount += 1;

			// If single use, just set the pressed body count to 1
			if (IsSingleUse)
				_pressedBodyCount = 1;

			if (_pressedBodyCount >= 1)
			{
				GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").PitchScale = 1.0f;
				GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").Play();
				EmitSignal(SignalName.Pressed);
				_animatedSprite.Play("pressed");
			}
		}
	}

	public void _OnBodyExited(Node2D body)
	{
		if (IsSingleUse)
			return;

		_pressedBodyCount -= 1;

		if (_pressedBodyCount < 1)
		{
			GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").PitchScale = .8f;
			GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").Play();
			EmitSignal(SignalName.Unpressed);
			_animatedSprite.Play("unpressed");
		}
	}
}
