using Godot;
using GodotAdventure.Interfaces;
using System;

public partial class Npc : StaticBody2D, IInteractable
{
	[Export]
	private string[] _dialogueLines = [];
	private int _dialogueIndex = 0;

	private CanvasLayer _textBox;

	private ulong _activeInstanceId = 0;
	public ulong ActiveInstanceId
	{
		get { return _activeInstanceId; }
		set
		{
			_activeInstanceId = value;
		}
	} 

	public override void _Ready()
	{
		_textBox = GetNode<CanvasLayer>("CanvasLayer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Input.IsActionJustPressed("interact") && _activeInstanceId.Equals(GetInstanceId()) && _dialogueIndex != _dialogueLines.Length)
		{	
			GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D").Play();
			if (_dialogueIndex < _dialogueLines.Length)
			{
				_textBox.Visible = true;
				GetTree().Paused = true;
				_textBox.GetNode<Label>("DialogueLabel").Text = _dialogueLines[_dialogueIndex];
				_dialogueIndex += 1;
			}
		} 
		else if (Input.IsActionJustPressed("interact") && _activeInstanceId.Equals(GetInstanceId()) && _dialogueIndex == _dialogueLines.Length)
		{
			_textBox.Visible = false;
			GetTree().Paused = false;
			_dialogueIndex = 0;
		}
	}
}