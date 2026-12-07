
using Godot;
using System.Collections.Generic;

namespace DABank.Scripts;

public partial class BankPlayerUi : CanvasLayer
{
	private List<players> _players = new List<players>();

	private List<Label> _balanceLabels = new List<Label>();
	private List<Label> _payLabels = new List<Label>();
	private List<Label> _sharesLabels = new List<Label>();
	private List<Label> _worthLabels = new List<Label>();
	private List<Button> _payButtons = new List<Button>();

	private int _apexPrice = 100;
	private int _novaPrice = 75;
	private int _velaPrice = 125;

	private Label _marketLabel;
	private Label _messageLabel;
	private GridContainer _playerGrid;

	private bool _madePlayerCards = false;

	private Color _white = new Color(0.94f, 0.96f, 1.0f);
	private Color _green = new Color(0.31f, 0.87f, 0.67f);
	private Color _muted = new Color(0.65f, 0.70f, 0.79f);

	public override void _Ready()
	{
		MakeScreen();
	}

	public override void _Process(double delta)
	{
		if (_madePlayerCards == false)
		{
			FindPlayers();

			if (_players.Count > 0)
			{
				MakePlayerCards();
				_madePlayerCards = true;
			}
		}
		else
		{
			UpdatePlayerCards();
		}
	}

	private void FindPlayers()
	{
		_players.Clear();

		foreach (Node node in GetTree().GetNodesInGroup("bank_players"))
		{
			players player = node as players;

			if (player != null && _players.Count < 4)
			{
				_players.Add(player);
			}
		}
	}

	private void MakeScreen()
	{
		Control screen = new Control();
		screen.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
		AddChild(screen);

		PanelContainer mainPanel = new PanelContainer();
		mainPanel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
		mainPanel.OffsetLeft = 12;
		mainPanel.OffsetRight = -12;
		mainPanel.OffsetTop = 12;
		mainPanel.OffsetBottom = 450;
		mainPanel.AddThemeStyleboxOverride(
			"panel",
			MakePanelStyle(new Color(0.04f, 0.06f, 0.10f))
		);
		screen.AddChild(mainPanel);

		MarginContainer margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 12);
		margin.AddThemeConstantOverride("margin_right", 12);
		margin.AddThemeConstantOverride("margin_top", 10);
		margin.AddThemeConstantOverride("margin_bottom", 10);
		mainPanel.AddChild(margin);

		VBoxContainer mainBox = new VBoxContainer();
		mainBox.AddThemeConstantOverride("separation", 10);
		margin.AddChild(mainBox);

		HBoxContainer header = new HBoxContainer();
		header.AddThemeConstantOverride("separation", 12);
		mainBox.AddChild(header);

		VBoxContainer titleBox = new VBoxContainer();
		titleBox.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		titleBox.AddChild(MakeLabel("DA BANK", 24, _green));
		titleBox.AddChild(
			MakeLabel("LOCAL PLAYER BANK & INVESTING", 11, _muted)
		);
		header.AddChild(titleBox);

		_marketLabel = MakeLabel(
			"APEX $100  |  NOVA $75  |  VELA $125",
			13,
			_white
		);
		_marketLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		header.AddChild(_marketLabel);

		Button dayButton = new Button();
		dayButton.Text = "Advance Market";
		dayButton.Pressed += AdvanceMarket;
		header.AddChild(dayButton);

		_playerGrid = new GridContainer();
		_playerGrid.Columns = 4;
		_playerGrid.AddThemeConstantOverride("h_separation", 10);
		_playerGrid.AddThemeConstantOverride("v_separation", 10);
		mainBox.AddChild(_playerGrid);

		_messageLabel = MakeLabel("Waiting for players...", 13, _muted);
		mainBox.AddChild(_messageLabel);
	}

	private void MakePlayerCards()
	{
		for (int i = 0; i < _players.Count; i++)
		{
			MakePlayerCard(_players[i]);
		}

		_messageLabel.Text =
            "Buy shares, sell shares, and grow your money. "
			+ "Pay adds $25 every 5 seconds when it is turned on.";

		UpdatePlayerCards();
	}

	private void MakePlayerCard(players player)
	{
		PanelContainer card = new PanelContainer();
		card.CustomMinimumSize = new Vector2(300, 0);
		card.AddThemeStyleboxOverride(
			"panel",
			MakePanelStyle(new Color(0.08f, 0.11f, 0.17f))
		);
		_playerGrid.AddChild(card);

		MarginContainer margin = new MarginContainer();
		margin.AddThemeConstantOverride("margin_left", 10);
		margin.AddThemeConstantOverride("margin_right", 10);
		margin.AddThemeConstantOverride("margin_top", 8);
		margin.AddThemeConstantOverride("margin_bottom", 8);
		card.AddChild(margin);

		VBoxContainer box = new VBoxContainer();
		box.AddThemeConstantOverride("separation", 5);
		margin.AddChild(box);

		box.AddChild(MakeLabel(player.Name, 20, _green));

		Label balanceLabel = MakeLabel("Money: $0", 16, _white);
		_balanceLabels.Add(balanceLabel);
		box.AddChild(balanceLabel);

		Label worthLabel = MakeLabel("Net worth: $0", 14, _white);
		_worthLabels.Add(worthLabel);
		box.AddChild(worthLabel);

		Label payLabel = MakeLabel("Pay: ON", 13, _muted);
		_payLabels.Add(payLabel);
		box.AddChild(payLabel);

		Label sharesLabel = MakeLabel("Shares: none", 12, _muted);
		_sharesLabels.Add(sharesLabel);
		box.AddChild(sharesLabel);

		Button payButton = new Button();
		payButton.Pressed += () => TogglePay(player);
		_payButtons.Add(payButton);
		box.AddChild(payButton);

		box.AddChild(MakeLabel("STOCKS", 12, _green));

		AddStockRow(box, player, "APEX", 0);
		AddStockRow(box, player, "NOVA", 1);
		AddStockRow(box, player, "VELA", 2);
	}

	private void AddStockRow(
		VBoxContainer box,
		players player,
		string stockName,
		int stockNumber
	)
	{
		HBoxContainer row = new HBoxContainer();
		row.AddThemeConstantOverride("separation", 5);
		box.AddChild(row);

		Label nameLabel = MakeLabel(stockName, 13, _white);
		nameLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		row.AddChild(nameLabel);

		Button buyButton = new Button();
		buyButton.Text = "Buy";
		buyButton.CustomMinimumSize = new Vector2(58, 28);
		buyButton.Pressed += () => BuyStock(player, stockNumber);
		row.AddChild(buyButton);

		Button sellButton = new Button();
		sellButton.Text = "Sell";
		sellButton.CustomMinimumSize = new Vector2(58, 28);
		sellButton.Pressed += () => SellStock(player, stockNumber);
		row.AddChild(sellButton);
	}

	private void TogglePay(players player)
	{
		if (player.pay >= 1)
		{
			player.pay = 0;
			_messageLabel.Text = player.Name + " turned pay off.";
		}
		else
		{
			player.pay = 1;
			_messageLabel.Text = player.Name + " turned pay on.";
		}

		UpdatePlayerCards();
	}

	private void BuyStock(players player, int stockNumber)
	{
		int price = GetStockPrice(stockNumber);

		if (player.balance < price)
		{
			_messageLabel.Text =
				player.Name + " does not have enough money.";
			return;
		}

		player.balance -= price;

		if (stockNumber == 0)
		{
			player.apexShares += 1;
		}
		else if (stockNumber == 1)
		{
			player.novaShares += 1;
		}
		else
		{
			player.velaShares += 1;
		}

		_messageLabel.Text = player.Name + " bought 1 "
			+ GetStockName(stockNumber) + " share.";

		UpdatePlayerCards();
	}

	private void SellStock(players player, int stockNumber)
	{
		int shares = 0;

		if (stockNumber == 0)
		{
			shares = player.apexShares;
		}
		else if (stockNumber == 1)
		{
			shares = player.novaShares;
		}
		else
		{
			shares = player.velaShares;
		}

		if (shares < 1)
		{
			_messageLabel.Text =
				player.Name + " does not own that stock.";
			return;
		}

		if (stockNumber == 0)
		{
			player.apexShares -= 1;
		}
		else if (stockNumber == 1)
		{
			player.novaShares -= 1;
		}
		else
		{
			player.velaShares -= 1;
		}

		player.balance += GetStockPrice(stockNumber);

		_messageLabel.Text = player.Name + " sold 1 "
			+ GetStockName(stockNumber) + " share.";

		UpdatePlayerCards();
	}

	private void AdvanceMarket()
	{
		_apexPrice += (int)GD.RandRange(-15, 15);
		_novaPrice += (int)GD.RandRange(-10, 10);
		_velaPrice += (int)GD.RandRange(-20, 20);

		if (_apexPrice < 10) _apexPrice = 10;
		if (_novaPrice < 10) _novaPrice = 10;
		if (_velaPrice < 10) _velaPrice = 10;

		_messageLabel.Text =
			"The market changed. Check your shares and net worth.";

		UpdatePlayerCards();
	}

	private int GetStockPrice(int stockNumber)
	{
		if (stockNumber == 0) return _apexPrice;
		if (stockNumber == 1) return _novaPrice;

		return _velaPrice;
	}

	private string GetStockName(int stockNumber)
	{
		if (stockNumber == 0) return "APEX";
		if (stockNumber == 1) return "NOVA";

		return "VELA";
	}

	private int GetNetWorth(players player)
	{
		int stockValue = player.apexShares * _apexPrice;
		stockValue += player.novaShares * _novaPrice;
		stockValue += player.velaShares * _velaPrice;

		return player.balance + stockValue;
	}

	private void UpdatePlayerCards()
	{
		_marketLabel.Text = "APEX $" + _apexPrice
			+ "  |  NOVA $" + _novaPrice
			+ "  |  VELA $" + _velaPrice;

		for (int i = 0; i < _players.Count; i++)
		{
			players player = _players[i];

			_balanceLabels[i].Text =
				"Money: $" + player.balance.ToString("N0");

			_worthLabels[i].Text =
				"Net worth: $" + GetNetWorth(player).ToString("N0");

			if (player.pay >= 1)
			{
				_payLabels[i].Text = "Pay: ON (+$25 every 5 sec)";
				_payButtons[i].Text = "Turn Pay Off";
			}
			else
			{
				_payLabels[i].Text = "Pay: OFF";
				_payButtons[i].Text = "Turn Pay On";
			}

			_sharesLabels[i].Text = "Shares: APEX "
				+ player.apexShares
				+ " | NOVA " + player.novaShares
				+ " | VELA " + player.velaShares;
		}
	}

	private Label MakeLabel(string text, int size, Color color)
	{
		Label label = new Label();
		label.Text = text;
		label.AddThemeFontSizeOverride("font_size", size);
		label.AddThemeColorOverride("font_color", color);

		return label;
	}

	private StyleBoxFlat MakePanelStyle(Color color)
	{
		StyleBoxFlat style = new StyleBoxFlat();

		style.BgColor = color;
		style.CornerRadiusTopLeft = 8;
		style.CornerRadiusTopRight = 8;
		style.CornerRadiusBottomLeft = 8;
		style.CornerRadiusBottomRight = 8;

		style.ContentMarginLeft = 8;
		style.ContentMarginRight = 8;
		style.ContentMarginTop = 8;
		style.ContentMarginBottom = 8;

		return style;
	}
}
