using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Node
{
    [Export] public PlayerReferences _p1, _p2;

    [ExportGroup("UI")] [Export] public Healthbar _healthbar;
    [Export] public PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel, _abilityDetailsLabel;
    [Export] public SelectionArrow _selectionArrow;


    public bool isHardMode = false;
    public bool isMultiplayer = false;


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
        await matchSystem.OnActivePlayerChange();
    }

    public bool hasP1Drawn;
    public bool canAttack;

    //AdditionalScripts
    public MatchSystem matchSystem;
    private FightingSystem fightingSystem;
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
            InitSynchronizer();

        Mediator.Instance.SetMatch(this);

        matchSystem = new MatchSystem(this);
        fightingSystem = new FightingSystem(this);
        summonSystem = new SummonSystem(this);

        matchSystem.Start();
    }

    private void InitSynchronizer()
    {
        MultiplayerSynchronizer synchronizer = new();
        NodePath path;

        foreach (var c in _p1.creaturesDeck.cardArray)
        {
            path = new($"{c.GetPath()}:position");
            synchronizer.GetReplicationConfig().AddProperty(path);
        }
        
        synchronizer.ReplicationConfig = new SceneReplicationConfig();
        synchronizer.SetMultiplayerAuthority(1);
        AddChild(synchronizer);
    }
    
    public void DrawFormDeck(Deck d)
    {
        if (activePlayer != 1
            || d.GetParent().IsInGroup("P2")) return;
        if (summonSystem.removedCreaturesQueue.Count != 0 || hasP1Drawn) return;
        if (d.cardArray.Count == 0)
        {
            _communicationLabel.NewHint("This deck is empty");
            return;
        }

        _p1.DrawFrom(d);
        hasP1Drawn = true;
        _communicationLabel.NewHint("Select a card");
    }

    public async Task Fight()
    {
        if (activePlayer == 1)
        {
            await fightingSystem.P1Attacks();
            return;
        }

        await fightingSystem.P2Attacks();
    }

}