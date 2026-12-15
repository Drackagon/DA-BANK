using Godot;
using DABank.Scripts;

public partial class TradingTerminal : CanvasLayer
{
	private players player;
	private Label cashLabel;
	private Label sharesLabel;
	private Label messageLabel;
	private LineEdit quantityInput;

	private const float SharePrice = 100.0f;

	public void Setup(DABank.Scripts.players targetPlayer)
	{
		player = targetPlayer;
		BuildInterface();
		UpdateLabels();
	}

	private void BuildInterface()
	{
		Control root = new Control();
		root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		AddChild(root);

		ColorRect background = new ColorRect();
		background.Color = new Color(0, 0, 0, 0.75f);
		background.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		root.AddChild(background);

		Panel panel = new Panel();
		panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.Center);
		panel.Position = new Vector2(-250, -220);
		panel.Size = new Vector2(500, 440);
		root.AddChild(panel);

		VBoxContainer layout = new VBoxContainer();
		layout.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		layout.AddThemeConstantOverride("separation", 16);
		panel.AddChild(layout);

		Label title = new Label();
		title.Text = "DA-BANK INVESTING";
		title.HorizontalAlignment = HorizontalAlignment.Center;
		title.AddThemeFontSizeOverride("font_size", 28);
		layout.AddChild(title);

		Label priceLabel = new Label();
		priceLabel.Text = "DEMO SHARE PRICE: $100.00";
		priceLabel.HorizontalAlignment = HorizontalAlignment.Center;
		layout.AddChild(priceLabel);

		cashLabel = new Label();
		layout.AddChild(cashLabel);

		sharesLabel = new Label();
		layout.AddChild(sharesLabel);

		quantityInput = new LineEdit();
		quantityInput.PlaceholderText = "Number of shares";
		quantityInput.Text = "1";
		layout.AddChild(quantityInput);

		HBoxContainer buttons = new HBoxContainer();
		layout.AddChild(buttons);

		Button buyButton = new Button();
		buyButton.Text = "BUY";
		buyButton.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		buyButton.Pressed += BuyShares;
		buttons.AddChild(buyButton);

		Button sellButton = new Button();
		sellButton.Text = "SELL";
		sellButton.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		sellButton.Pressed += SellShares;
		buttons.AddChild(sellButton);

		messageLabel = new Label();
		messageLabel.Text = "Choose how many shares to trade.";
		messageLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		layout.AddChild(messageLabel);

		Button closeButton = new Button();
		closeButton.Text = "CLOSE TERMINAL";
		closeButton.Pressed += CloseTerminal;
		layout.AddChild(closeButton);
	}

	private int GetQuantity()
	{
		if (int.TryParse(quantityInput.Text, out int quantity))
			return quantity;

		return 0;
	}

	private void BuyShares()
	{
		if (player == null)
			return;

		int quantity = GetQuantity();

		if (quantity <= 0)
		{
			messageLabel.Text = "Enter a valid share quantity.";
			return;
		}

		float cost = quantity * SharePrice;

		if (player.balance < cost)
		{
			messageLabel.Text = "Not enough cash to buy these shares.";
			return;
		}

		float oldTotal = player.SharesOwned * player.AverageShareCost;
		player.balance -= (int)cost;
		player.SharesOwned += quantity;
		player.AverageShareCost = (oldTotal + cost) / player.SharesOwned;

		messageLabel.Text = "Shares purchased successfully!";
		UpdateLabels();
	}

	private void SellShares()
	{
		if (player == null)
			return;

		int quantity = GetQuantity();

		if (quantity <= 0)
		{
			messageLabel.Text = "Enter a valid share quantity.";
			return;
		}

		if (quantity > player.SharesOwned)
		{
			messageLabel.Text = "You don't own that many shares.";
			return;
		}

		player.balance += (int)(quantity * SharePrice);
		player.SharesOwned -= quantity;

		if (player.SharesOwned == 0)
			player.AverageShareCost = 0;

		messageLabel.Text = "Shares sold successfully!";
		UpdateLabels();
	}

	private void UpdateLabels()
	{
		if (player == null)
			return;

		cashLabel.Text = $"Available Cash: ${player.balance:N2}";
		sharesLabel.Text = $"Shares Owned: {player.SharesOwned} | Average Cost: ${player.AverageShareCost:N2}";
	}

	public void CloseTerminal()
	{
		if (player != null)
			player.TradingTerminalOpen = false;

		QueueFree();
	}
}
