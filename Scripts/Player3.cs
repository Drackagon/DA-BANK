using Godot;
using System;
namespace DABank.Scripts;

public partial class Player3 : players
{
	public override void _Ready()
	{
		DeviceId = 2;
		base._Ready();
	}
}
