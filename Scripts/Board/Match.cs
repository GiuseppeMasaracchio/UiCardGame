using Godot;
using System.Threading.Tasks;

public partial class MatchSystem (BoardReferences boardRef) : Node
{
	public void Start()
	{
		if (boardRef.isHardMode)
		{
			boardRef._p1.creaturesDeck.cardArray.Shuffle();
			boardRef._p2.creaturesDeck.cardArray.Shuffle();
		}
		
		boardRef._p1.DrawStartingHand();
		boardRef._p2.DrawStartingHand();
		
		boardRef.activePlayer = GD.RandRange(1, 2);
	}

	public async Task PassButtonPressed()
	{
		await PassTurn();
		if(!boardRef.hasP1Drawn)
			boardRef._passButton.Reset();
	}
			
	private async Task PassTurn()
	{
		if (boardRef.summonSystem._creatureToSummon != null) return;
		if (boardRef.activePlayer == 1 && !boardRef.hasP1Drawn) return;
		
		if (boardRef.canAttack) 
			await boardRef.Fight();
		
		else boardRef.canAttack = true;

		boardRef.activePlayer = (boardRef.activePlayer == 1) ? 2 : 1;
	}
				
	public async Task OnActivePlayerChange()
	{
		if (boardRef.activePlayer == 2)
		{
			if (boardRef.isMultiplayer)
				return;
			
			boardRef._communicationLabel.NewHint("Player2 is playing");
			boardRef._p2.StartTurn();
			
			if (boardRef.isHardMode)
				await boardRef._p2.PlayHardMode(boardRef._p1);
			else
				await boardRef._p2.PlayEasyMode();
			
			boardRef._communicationLabel.NewHint("Player2 turn ended");
			PassTurn();
			return;
		}
					
		boardRef._p1.StartTurn();
		boardRef.hasP1Drawn = false;
		boardRef._communicationLabel.NewHint("Select a deck to draw");
		Mediator.Instance.StartHighlighting(boardRef._p1.creaturesDeck);
		boardRef._passButton.Reset();
	}

	public async Task End(string winner)
	{
		boardRef.activePlayer = 0;

		Mediator.Instance.StopHighlighting();
		
		boardRef._communicationLabel.NewHint($"{winner} wins!");
		await Task.Delay(500);
		
		
		if (!boardRef.isHardMode)
		{
			boardRef._p1.ResetDecks();
			await Mediator.Instance.SavePlayerDeck(boardRef._p1.creaturesDeck);
		}
		
		Mediator.Instance.NewScene(GameTypes.ScenesID.MainMenu);
	}
}
