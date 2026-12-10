using Godot;
using System.Threading.Tasks;

public partial class MultiplayerMatch(BoardReferences boardRef) : Node , IMatch
{
	private FightingSystem fightingSystem;
	
	private bool isTurnPassed = false;
	private string hint;
	private bool canAttack;
	public bool hasPlayerDrawn { get; set; }
	private int _aP;
	public int activePlayer
	{
		get => _aP;
		set
		{
			if (value == _aP)
				return;
			
			_aP = value;
			OnActivePlayerChange();
		}
	}
	private void OnActivePlayerChange()
	{
		if (activePlayer == 0)
			return;
		
		if(boardRef.isServer)
			hint = activePlayer == 2 ? "Guest's turn" : "Host's turn";
		else 
			hint = activePlayer == 1 ? "Guest's turn" : "Host's turn";
		
		boardRef._communicationLabel.NewHint(hint);
		
		if (activePlayer == 1)
		{
			hasPlayerDrawn = false;
			boardRef._playersRef.StartTurn();
			Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
			boardRef._passButton.Reset();
			return;
		}
		
		boardRef._opponentsRefs.StartTurn();
		Mediator.Instance.StartHighlighting(boardRef._opponentsRefs.creaturesDeck);
		boardRef._passButton.Reset();
	}
	
	//Gli RPC funzionano solo se gli script dove vengono chiamati hanno lo stesso nome su tutti i dispositivi
	public override void _Ready() => Name = "MultiplayerMatch";

	public void Start()
	{
		fightingSystem = new FightingSystem(boardRef);
		
		if (!boardRef._playersRef.ready
		    || !boardRef._opponentsRefs.ready)
			return;
		
		
		boardRef._playersRef.creaturesDeck.cardArray.Shuffle();
	
		
		boardRef._playersRef.DrawStartingHand();
		boardRef._opponentsRefs.DrawStartingHand();

		if (!boardRef.isMultiplayer 
		    || boardRef.isServer)
			return;
		
		//Guest chiede al server di cominciare per evitare Race Condition
		RpcId(1, nameof(RequestFirstTurnFromServer));
	}
	
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = false, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void RequestFirstTurnFromServer()
	{
		activePlayer = GD.RandRange(1, 2);
		Rpc(nameof(SynchronizeGuestsFirstTurn), activePlayer);
	}
	
	//Inverti il turno per il guest
	[Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = false, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void SynchronizeGuestsFirstTurn(int turn)
	{
		if (boardRef.isServer)
			return;
		
		activePlayer = (turn == 1) ? 2 : 1;
	} 

	public async Task OnPassButtonPress()
	{
		if (activePlayer != 1 || isTurnPassed)
			return;

		
		if (!hasPlayerDrawn)
			boardRef._passButton.Reset();
		else if (boardRef.summonSystem._creatureToSummon == null)
			Rpc(nameof(OnPassButtonPressWrap));
	}
	
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public async void OnPassButtonPressWrap()
	{
		await PassTurn();
	}
	
	private async Task PassTurn()
	{
		isTurnPassed = true;

		boardRef._passButton._timer.Stop();
		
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
