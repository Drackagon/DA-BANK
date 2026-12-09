using Godot;
using System;
namespace DABank.Scripts;

public partial class Player4 : players
{
	public override void _Ready()
	{
		DeviceId = 3;
		base._Ready();
	}
}
