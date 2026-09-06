using Godot;
using System.Threading.Tasks;

public partial class Match : BoardReferences
{
	
	public void Start()
	{
		_p1.DrawStartingHand();
		_p2.DrawStartingHand();

		activePlayer = GD.RandRange(1, 2);
	}

	public void PassButtonPressed()
	{
		PassTurn();
		_passButton.Reset();
	}
	
	private void PassTurn()
	{
		if (_creatureToSummon != null) return;
		if (activePlayer == 1 && !hasP1Drawn) return;
			
		if (canAttack) Fight();
		else canAttack = true;

		activePlayer = (activePlayer == 1) ? 2 : 1;
	}
		
	public async void OnActivePlayerChange()
	{
		if (activePlayer == 2)
		{
			_communicationLabel.NewHint("Player2 is playing");
			_p2.StartTurn();
			await _p2.PlayTurn();
			PassTurn();
			_communicationLabel.NewHint("Player2 turn ended");
			return;
		}
			
		_p1.StartTurn();
		hasP1Drawn = false;
		_communicationLabel.NewHint("Select a deck to draw");
		_passButton.Reset();
	}

	public async void End(string winner)
	{
		activePlayer = 0;

		_communicationLabel.NewHint($"{winner} wins!");
		await Task.Delay(1500);
		GetTree().Quit();
	}
}
