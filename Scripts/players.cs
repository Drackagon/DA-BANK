using Godot;

namespace DABank.Scripts;

public partial class players: CharacterBody2D
{
    public float Speed = 300.0f;
    public const float Deadzone = 0.2f;

    public int balance = 0;
    public int payCheck = 25;
    public int pay = 0;
    
    [Export]
    public int DeviceId { get; set; } = 0;

    private AnimatedSprite2D _animatedSprite;
    public GameManager _gamemanager;

    public override void _Ready()
    {
        _gamemanager = GetNode<GameManager>("/root/GameManager");
        _gamemanager._player = this;
        
        GD.Print(DeviceId);
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    public Timer PayTime()
    {
        var payTimer = new Timer();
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

        if (Input.IsActionPressed("sprint"))
        {
            Speed = 500.0f;
        }
        else
        {
            Speed = 300.0f;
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
            GD.Print("Pay = True");
            balance += payCheck;
            GD.Print(balance);
        }

            
    }
}