
using Godot;

namespace DABank.Scripts;

public partial class TradingTerminal : Control
{
	private Button BuyButton;
	private Button SellButton;
	private Label TitleLabel;

	private RandomNumberGenerator Random = new RandomNumberGenerator();

	public override void _Ready()
	{
		Random.Randomize();

		BuyButton = GetNode<Button>("TerminalPanel/BuyButton");
		SellButton = GetNode<Button>("TerminalPanel/SellButton");
		TitleLabel = GetNode<Label>("TerminalPanel/TitleLabel");

		BuyButton.Pressed += OnBuyButtonPressed;
		SellButton.Pressed += OnSellButtonPressed;
	}

	private void OnBuyButtonPressed()
	{
		ProcessTrade("BUY");
	}

	private void OnSellButtonPressed()
	{
		ProcessTrade("SELL");
	}

	private void ProcessTrade(string tradeType)
	{
		string MapName = GetTree().CurrentScene.Name.ToString().ToLower();

		int LoseChance;

		if (MapName == "map")
		{
			LoseChance = 75;
		}
		else if (MapName == "map2")
		{
			LoseChance = 50;
		}
		else
		{
			GD.Print("Map not recognized: " + MapName);
			return;
		}

		int Roll = Random.RandiRange(1, 100);

		if (Roll <= LoseChance)
		{
			TitleLabel.Text = tradeType + " - YOU LOST!";
			GD.Print(tradeType + " | LOSS | Map: " + MapName);
		}
		else
		{
			TitleLabel.Text = tradeType + " - YOU WON!";
			GD.Print(tradeType + " | WIN | Map: " + MapName);
		}
	}
}
