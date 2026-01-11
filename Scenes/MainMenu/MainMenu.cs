using Godot;
using System;

public partial class MainMenu : Control
{
	private void _OnStartButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/GameScene/game_scene.tscn");
	}

	private void _OnQuitButtonPressed()
	{
		GetTree().Quit();
	}
}
