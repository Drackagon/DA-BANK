
using Godot;

namespace DABank.Scripts;

public partial class players : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float Deadzone = 0.2f;

	[Export]
	public int balance = 1000;

	[Export]
	public int pay = 0;
	
	public int payCheck=25;
	Public GameManager _gamemanager;
	

	[Export]
	public int DeviceId { get; set; } = 0;

	public int apexShares = 0;
	public int novaShares = 0;
	public int velaShares = 0;

	private AnimatedSprite2D _animatedSprite;

	public override void _Ready()
	AddToGroup("bank_players");
	_gamemanager = GetNode<GameManager>("/root/GameManager");
	{
		AddToGroup("bank_players");

		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		Timer payTimer = PayTime();
		payTimer.Timeout += payTick;
		payTimer.Start();

		GD.Print(Name + " controller: " + DeviceId);
	}

	public Timer PayTime()
	{
		Timer payTimer = new Timer();
		AddChild(payTimer);
		payTimer.WaitTime = 5.0f;
		return payTimer;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		Vector2 direction = new Vector2(
			Input.GetJoyAxis(DeviceId, JoyAxis.LeftX),
			Input.GetJoyAxis(DeviceId, JoyAxis.LeftY)
		);

		if (direction.Length() < Deadzone)
		{
			direction = Vector2.Zero;
		}
		else
		{
			direction = direction.Normalized();
		}

		if (direction == Vector2.Zero)
		{
			_animatedSprite.Play("Idle");
		}
		else
		{
			if (Mathf.Abs(direction.X) >= Mathf.Abs(direction.Y))
			{
				if (direction.X > 0)
				{
					_animatedSprite.Play("Right");
					_animatedSprite.FlipH = false;
				}
				else if (direction.X < 0)
				{
					_animatedSprite.Play("Left");
					_animatedSprite.FlipH = false;
				}
			}
			else
			{
				if (direction.Y > 0)
				{
					_animatedSprite.Play("Down");
				}
				else if (direction.Y < 0)
				{
					_animatedSprite.Play("Up");
				}
			}
		}

		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Y = direction.Y * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public void payTick()
	{
		if (pay >= 1)
		{
			balance += 25;
			GD.Print(Name + " balance: $" + balance);
		}
	}
}
