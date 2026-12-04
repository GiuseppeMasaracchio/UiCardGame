using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Node
{
    [Export] public PlayerReferences _playersRef, _opponentsRefs;
    [Export] public MultiplayerSynchronizer _synchronizer;

    [ExportGroup("UI")] [Export] public Healthbar _healthbar;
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

            if (!isServer)
                assignedGroup = "P2";
            
            InitSynchronizer();
        }

        Mediator.Instance.SetBoardRefrences(this);

        matchSystem = new MatchSystem(this);
        summonSystem = new SummonSystem(this);
        
        _playersRef.SetBoardReferences(this);
        _opponentsRefs.SetBoardReferences(this);
    }

    public void SetMatchAndStart(Deck playersDeck, Deck opponentsDeck)
    {
        _playersRef.SetCreaturesDeck(playersDeck);
        _opponentsRefs.SetCreaturesDeck(opponentsDeck);
        
        matchSystem.Start();
    }

    private void InitSynchronizer()
    {
        NodePath path;

        foreach (var c in _playersRef.creaturesDeck.cardArray)
        {
            path = new($"{c.GetPath()}:position");
            _synchronizer.ReplicationConfig.AddProperty(path);
        }

        foreach (var c in _opponentsRefs.creaturesDeck.cardArray)
        {
            path = new($"{c.GetPath()}:position");
            _synchronizer.ReplicationConfig.AddProperty(path);
        }
        
        _synchronizer.SetMultiplayerAuthority(1);
    }
}