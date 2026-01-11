using Godot;
using System;

public partial class LockedDoor : StaticBody2D
{
	[Export]
	public int ButtonsNeeded = 1;
	private int _buttonsPressed = 0;

	public override void _Ready()
	{
		if (SceneManager.isDungeon1Opened)
		{
			Visible = false;
			GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
		}
	}

	public void _OnPuzzleButtonPressed()
	{
		_buttonsPressed += 1;

		if (_buttonsPressed >= ButtonsNeeded)
		{			
			Visible = false;
			GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", true);
			SceneManager.isDungeon1Opened = true;
		}

	}

	public void _OnPuzzleButtonUnpressed()
	{
		_buttonsPressed -= 1;
		Visible = true;
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred("disabled", false);
	}
}
