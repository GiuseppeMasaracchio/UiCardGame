using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Control
{
    [Export] public PlayerReferences _playersRef, _opponentsRefs;

    [ExportGroup("UI")] 
    [Export] public Healthbar _healthbar;
    [Export] public PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel, _abilityDetailsLabel;
    [Export] public SelectionArrow _selectionArrow;


    public bool isHardMode = false;
    public bool isMultiplayer = false;
    public bool isServer;


    //AdditionalScripts
    public SummonSystem summonSystem;
    public MultiplayerSystem multiplayerSystem;
    public IMatch match;

    //Provvisorio
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Esc"))
            GetTree().Quit();

        if (Input.IsActionJustPressed("Right Click"))
            summonSystem.Cancel();
    }

    public override void _Ready()
    {
        foreach (var c in _playersRef.creaturesDeck.cardArray)
        {
            c.RemoveFromGroup("P2");
            c.AddToGroup("P1");
        }

        foreach (var c in _opponentsRefs.creaturesDeck.cardArray)
        {
            c.RemoveFromGroup("P1");
            c.AddToGroup("P2");
        }

        Mediator.Instance.SetBoardRefrences(this);

        summonSystem = new SummonSystem(this);
        
        _playersRef.SetBoardReferences(this);
        _opponentsRefs.SetBoardReferences(this);
        
        
        if (isMultiplayer)
        {
            isServer = Multiplayer.GetUniqueId() == 1;
            multiplayerSystem = new MultiplayerSystem();
            
            multiplayerSystem.SetReferences(_playersRef, _opponentsRefs, isServer);
            match = new MultiplayerMatch(this);
            
            match.Start();
            return;
        }
        
        match = new SinglePlayerMatch(this);
        match.Start();
    }

    public void Syncronize(Card card, Control target)
    {
        var cardIdx = multiplayerSystem.GetIndexFromCard(card);
        var destinationIdx = multiplayerSystem.GetIndexFromDestination(target);

        if (cardIdx == -1 || destinationIdx == -1)
            return;
        
        Rpc(nameof(SynchronizeFromIndex),  cardIdx, destinationIdx);
    }
    
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SynchronizeFromIndex(int cardId, int targetId)
    {
       var cardToMove = multiplayerSystem.GetCardFomIndex(cardId);
       var target = multiplayerSystem.GetDestinationFromIndex(targetId);

       if (cardToMove == null || target == null)
           return;
       
       cardToMove.TransferTo(target);
    }

    private string hint;
    //ActivePlayerSync
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = false, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void ChangeTurnForGuest(int turnID)
    {
        match.activePlayer = (turnID == 1) ? 2 : 1;
        hint = match.activePlayer == 1 ? "Guest's turn" : "Host's turn";
        _communicationLabel.NewHint(hint);
    }
    
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void ChangeTurnForHost(int turnID)
    {
        if (!isServer)
            return;
        
        match.activePlayer = (turnID == 1) ? 2 : 1;
        hint = match.activePlayer == 2 ? "Guest's turn" : "Host's turn";
        _communicationLabel.NewHint(hint);
    }
}