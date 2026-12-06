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

    public string assignedGroup = "P1";

    //AdditionalScripts
    public MatchSystem matchSystem;
    public SummonSystem summonSystem;
    public MultiplayerSystem multiplayerSystem;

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
        if (isMultiplayer)
        {
            isServer = Multiplayer.GetUniqueId() == 1;
            multiplayerSystem = new MultiplayerSystem();
            
            multiplayerSystem.SetReferences(_playersRef, _opponentsRefs);

            if (!isServer)
            {
                assignedGroup = "P2";
                //Flip board
                RotationDegrees += 180;
                Position = Size;
                //Flip UI
              ((Control)_healthbar.GetParent()).RotationDegrees += 180;
              ((Control)_healthbar.GetParent()).Position = ((Control)_healthbar.GetParent()).Size;
            }
        }

        Mediator.Instance.SetBoardRefrences(this);

        matchSystem = new MatchSystem(this);
        summonSystem = new SummonSystem(this);
        
        _playersRef.SetBoardReferences(this);
        _opponentsRefs.SetBoardReferences(this);
        
        matchSystem.Start();
    }

    public void Syncronize(Card card, Control target)
    {
        var cardIdx = multiplayerSystem.GetIndexFromCard(card);
        var destinationIdx = multiplayerSystem.GetIndexFromDestination(target);

        if (destinationIdx != -1 || cardIdx != -1)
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

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = false, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void SynchronizeGuestsTurn(int turnID)
    {
        matchSystem.activePlayer = turnID;
    }
}