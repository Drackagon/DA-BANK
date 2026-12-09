using Godot;
using System;
namespace DABank.Scripts;

public partial class Player2 : players
{
	public override void _Ready()
	{
		DeviceId = 1;
		base._Ready();
	}
}
