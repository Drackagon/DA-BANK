
using Godot;

public partial class GameManager : Node
{
	public int TeamBalance { get; private set; } = 0;

	public void AddTeamMoney(int amount)
	{
		if (amount <= 0)
			return;

		TeamBalance += amount;
		GD.Print("Team Balance: $" + TeamBalance);
	}

	public bool SpendTeamMoney(int amount)
	{
		if (amount <= 0 || TeamBalance < amount)
			return false;

		TeamBalance -= amount;
		return true;
	}

	public void ResetTeam()
	{
		TeamBalance = 0;
	}
}
