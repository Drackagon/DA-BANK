using Godot;
using System;

public partial class Investing : Control
{
	
	public GameManager _gamemanager;
	
	[Export] public LineEdit Amount2Invest;
	[Export] public Button BuyButton;
	[Export] public Button SellButton;
	[Export] public Label Balance;
	[Export] public Label Label3;
	
	private RandomNumberGenerator _random = new RandomNumberGenerator();

	private int InvestedAmount = 0;
	private int InvestmentValue = 0;

	private bool HasInvestment = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gamemanager = GetNode<GameManager>("/root/GameManager");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
