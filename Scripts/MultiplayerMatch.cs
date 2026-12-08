using Godot;
using System.Threading.Tasks;

public partial class MultiplayerMatch(BoardReferences boardRef) : Node
{
	private int _aP;
	public int activePlayer
	{
		get => _aP;
		set
		{
			if (value == _aP)
				return;
			
			_aP = value;
			ActivePlayerChangeVsGuest();
		}
	}
	
	private bool canAttack;
	public bool hasPlayerDrawn;
	

	private FightingSystem fightingSystem;

	public void Start()
	{
		fightingSystem = new FightingSystem(boardRef);
		
		if (!boardRef._playersRef.ready
		    || !boardRef._opponentsRefs.ready)
			return;
		
		
		boardRef._playersRef.creaturesDeck.cardArray.Shuffle();
		boardRef._opponentsRefs.creaturesDeck.cardArray.Shuffle();
	
		
		boardRef._playersRef.DrawStartingHand();
		boardRef._opponentsRefs.DrawStartingHand();

		if (!boardRef.isMultiplayer 
		    || !boardRef.isServer)
			return;
		
		activePlayer = GD.RandRange(1, 2);
		boardRef.Rpc(nameof(boardRef.ChangeTurnForGuest), activePlayer);
	}
	
	private void ActivePlayerChangeVsGuest()
	{
		if (activePlayer == 1)
		{
			boardRef._playersRef.StartTurn();
			boardRef._communicationLabel.NewHint("Host's turn");
			Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
			boardRef._passButton.Reset();
			return;
		}
		
		boardRef._opponentsRefs.StartTurn();
		boardRef._communicationLabel.NewHint("Guest's turn");
		Mediator.Instance.StartHighlighting(boardRef._opponentsRefs.creaturesDeck);
		boardRef._passButton.Reset();
	}
	
	public async Task PassButtonPressed()
	{
		await PassTurn();
		if(!hasPlayerDrawn)
			boardRef._passButton.Reset();
	}
			
	private bool isTurnPassed = false;
	
	private async Task PassTurn()
	{
		if (isTurnPassed 
		    || !hasPlayerDrawn
		    || boardRef.summonSystem._creatureToSummon != null)
			return;
		
		isTurnPassed = true;

		
		//Attacca a partire dal 2° turno
		if (canAttack) 
			await fightingSystem.Fight(activePlayer);
		else 
			canAttack = true;
		
		activePlayer = (activePlayer == 1) ? 2 : 1;
		if (!boardRef.isMultiplayer)
			return;

		StringName methodToCall = boardRef.isServer ? 
			nameof(boardRef.ChangeTurnForGuest) 
			: nameof(boardRef.ChangeTurnForHost);
		
		boardRef.Rpc(methodToCall, activePlayer);
		
		isTurnPassed = false;
	}
	
	public async Task End(string winner)
	{
		var name = (boardRef.isServer && winner == "P1") ? 
			"Host" 
			: "Guest";
		
		activePlayer = 0;
		
		Mediator.Instance.StopHighlighting();
		
		boardRef._communicationLabel.NewHint($"{name} wins!");
		await Task.Delay(500);
		
		Mediator.Instance.NewScene(GameTypes.ScenesID.MainMenu);
	}
}
