using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Node
{
    [Export] public PlayerReferences _p1, _p2;
    
    [ExportGroup("UI")] 
    [Export] public Healthbar _healthbar;
    [Export] public PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel;

    [Export] public CardDetails _cardDetails;
    
    public Card _creatureToSummon;
    public Dictionary<Card, int> removedCreaturesQueue = new();
    
    private int _aP;
    public int activePlayer
    {
        get => _aP;
        set
        {
            if (_aP == value) return;
            _aP = value;
            match.OnActivePlayerChange();
        }
    }

    public bool hasP1Drawn;
    public bool canAttack;

    //AdditionalScripts
    public MatchSystem match;
    public FightingSystem FightingSystem;
    public SummonSystem SummonSystem;
    public AbilitiesSystem abilities;
    
    public override void _Ready()
    {
        Mediator.Instance.SetMatch(this);

        match = new(this);
        FightingSystem = new(this);
        SummonSystem = new(this);
        abilities =  new(this);
        _cardDetails.SetBoardReference(this);
        
        match.Start();
    }

    public void DrawFormDeck(Deck d)
    {
        if (activePlayer != 1 
            || d.GetParent().IsInGroup("P2")) return; 
        if (removedCreaturesQueue.Count != 0 || hasP1Drawn) return;
        if (d.cardArray.Count == 0)
        {
            _communicationLabel.NewHint("This deck is empty"); 
            return;
        } 
        _p1.DrawFrom(d); 
        hasP1Drawn = true; 
        _communicationLabel.NewHint("Select a card");
    }

    public void Fight()
    {
        if (activePlayer == 1) { 
            FightingSystem.Player1Fights();
            return; 
        }
        FightingSystem.Player2Fights();
    }
    
}