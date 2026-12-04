using Godot;
using System.Threading.Tasks;

public partial class MatchSystem (BoardReferences boardRef) : Node
{
    private int _aP;
    public int activePlayer
    {
	    get => _aP;
	    set
	    {
		    if (_aP == value) return;
		    _aP = value;
		    Foo();
	    }
    }
    
    private async void Foo()
    {
	    await OnActivePlayerChange();
    }
   
    private bool canAttack;
    public bool hasPlayerDrawn;
	

    private FightingSystem fightingSystem;

    public override void _Ready()
    {
	    fightingSystem = new(boardRef);
    }
    
	
	public void Start()
	{
		if (!boardRef._playersRef.ready
		    || !boardRef._opponentsRefs.ready)
			return;
		
		if (boardRef.isHardMode)
		{
			boardRef._playersRef.creaturesDeck.cardArray.Shuffle();
			boardRef._opponentsRefs.creaturesDeck.cardArray.Shuffle();
		}
		
		boardRef._playersRef.DrawStartingHand();
		boardRef._opponentsRefs.DrawStartingHand();
		
		
		activePlayer = GD.RandRange(1, 2);
	}

	public async Task PassButtonPressed()
	{
		await PassTurn();
		if(!hasPlayerDrawn)
			boardRef._passButton.Reset();
	}
			
	private async Task PassTurn()
	{
		if (boardRef.summonSystem._creatureToSummon != null) 
			return;
		if (boardRef.assignedGroup.Equals($"P{activePlayer}") && !hasPlayerDrawn) 
			return;
		
		
		if (canAttack) 
			await fightingSystem.Fight(activePlayer);
		else 
			canAttack = true;

		
		activePlayer = (activePlayer == 1) ? 2 : 1;

		if (boardRef.assignedGroup.Equals($"P{activePlayer}") && hasPlayerDrawn)
			hasPlayerDrawn = false;
	}
				
	public async Task OnActivePlayerChange()
	{
		if (activePlayer == 2)
		{
			boardRef._communicationLabel.NewHint("Player2 is playing");
			boardRef._opponentsRefs.StartTurn();
			
			if (boardRef.isHardMode)
				await boardRef._opponentsRefs.PlayHardMode(boardRef._playersRef);
			else
				await boardRef._opponentsRefs.PlayEasyMode();
			
			boardRef._communicationLabel.NewHint("Player2 turn ended");
			PassTurn();
			return;
		}
					
		boardRef._playersRef.StartTurn();
		boardRef._communicationLabel.NewHint("Select a deck to draw");
		Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
		boardRef._passButton.Reset();
	}

	public async Task End(string winner)
	{
		activePlayer = 0;

		Mediator.Instance.StopHighlighting();
		
		boardRef._communicationLabel.NewHint($"{winner} wins!");
		await Task.Delay(500);
		
		
		if (!boardRef.isHardMode)
		{
			boardRef._playersRef.ResetDecks();
			await Mediator.Instance.SavePlayerDeck(boardRef._playersRef.creaturesDeck);
		}
		
		Mediator.Instance.NewScene(GameTypes.ScenesID.MainMenu);
	}
}
