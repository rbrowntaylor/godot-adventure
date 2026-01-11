using Godot;
using System;

public partial class SecretWallLayer : TileMapLayer
{
	public void _EnableSecretWall()
	{
		Visible = true;
		CollisionEnabled = true;
	}

	public void _DisableSecretWall()
	{
		Visible = false;
		CollisionEnabled = false;
	}
}
