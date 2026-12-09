using Godot;
using System;
namespace DABank.Scripts;

public partial class Player1 : players
{
	public override void _Ready()
	{
		DeviceId = 0;
		base._Ready();
	}
}
