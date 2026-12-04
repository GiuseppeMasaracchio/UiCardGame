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

    public bool hasP1Drawn;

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
            
            InitSynchronizer();
        }

        Mediator.Instance.SetBoardRefrences(this);

        matchSystem = new MatchSystem(this);
        summonSystem = new SummonSystem(this);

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
        
        _synchronizer.SetMultiplayerAuthority(1);
    }
    
    public void DrawFormDeck(Deck d)
    {
        if (matchSystem.activePlayer != 1 || d.GetParent().IsInGroup("P2")) return;
        if (summonSystem.removedCreaturesQueue.Count != 0 || hasP1Drawn) return;
        if (d.cardArray.Count == 0)
        {
            _communicationLabel.NewHint("This deck is empty");
            return;
        }

        _playersRef.DrawFrom(d);
        hasP1Drawn = true;
        _communicationLabel.NewHint("Select a card");
    }

    // public async Task Fight()
    // {
    //     if (matchSystem.activePlayer == 1)
    //     {
    //         await fightingSystem.P1Attacks();
    //         return;
    //     }
    //
    //     await fightingSystem.P2Attacks();
    // }

}