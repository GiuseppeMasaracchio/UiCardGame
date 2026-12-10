using Godot;
using System.Threading.Tasks;

public partial class SinglePlayerMatch (BoardReferences boardRef) : Node , IMatch
{
    private int _aP;
    public int activePlayer
    {
	    get => _aP;
	    set
	    {
		    if (_aP == value) 
			    return;
		    _aP = value;
		    OnActivePlayerChangeWrap();
	    }
    }

    private async void OnActivePlayerChangeWrap()
    {
	    await OnActivePlayerChange();
    }
    
    private async Task OnActivePlayerChange()
    {
	    if(activePlayer == 1)
		    hasPlayerDrawn = false;
	    
	    if (activePlayer == 0)
		    return;
	    
	    if (activePlayer == 2)
	    {
		    boardRef._communicationLabel.NewHint("Opponent is playing");
		    boardRef._opponentsRefs.StartTurn();
			
		    if (boardRef.isHardMode)
			    await boardRef._opponentsRefs.PlayHardMode(boardRef._playersRef);
		    else
			    await boardRef._opponentsRefs.PlayEasyMode();
			
		    boardRef._communicationLabel.NewHint("Opponent's turn ended");
		    await PassTurn();
		    return;
	    }
					
	    boardRef._communicationLabel.NewHint("Your turn");
	    boardRef._playersRef.StartTurn();
	    boardRef._communicationLabel.NewHint("Select a deck to draw");
	    Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
	    boardRef._passButton.Reset();
    }
   
    private bool canAttack;
    public bool hasPlayerDrawn { get; set; }
	

    private FightingSystem fightingSystem;
    
    
	
	public void Start()
	{
	    fightingSystem = new FightingSystem(boardRef);
		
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

	public async Task OnPassButtonPress()
	{
		if (activePlayer != 1 || isTurnPassed)
			return;

		
		if (!hasPlayerDrawn)
			boardRef._passButton.Reset();
		else if (boardRef.summonSystem._creatureToSummon == null)
			await PassTurn();
	}

	private bool isTurnPassed = false;
	private async Task PassTurn()
	{
		isTurnPassed = true;
		
		//Attacca a partire dal 2° turno
		if (canAttack) 
			await fightingSystem.Fight(activePlayer);
		else 
			canAttack = true;
		
		activePlayer = (activePlayer == 1) ? 2 : 1;
		
		isTurnPassed = false;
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
