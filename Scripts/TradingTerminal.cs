
using Godot;

namespace DABank.Scripts;

public partial class TradingTerminal : Control
{
	private Button BuyButton;
	private Button SellButton;
	private Label TitleLabel;

	public override void _Ready()
	{
		BuyButton = GetNode<Button>("TerminalPanel/BuyButton");
		SellButton = GetNode<Button>("TerminalPanel/SellButton");
		TitleLabel = GetNode<Label>("TerminalPanel/TitleLabel");

		BuyButton.Pressed += OnBuyButtonPressed;
		SellButton.Pressed += OnSellButtonPressed;
	}

	private void OnBuyButtonPressed()
	{
		GD.Print("BUY button clicked!");
		TitleLabel.Text = "BUY ORDER SELECTED";
	}

	private void OnSellButtonPressed()
	{
		GD.Print("SELL button clicked!");
		TitleLabel.Text = "SELL ORDER SELECTED";
	}
}
