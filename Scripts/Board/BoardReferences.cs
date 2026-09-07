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

    public Match match;
    public Fighting fighting;
    public Summon summon;
    
    public override void _Ready()
    {
        Mediator.Instance.SetMatch(this);

        match = new(this);
        fighting = new(this);
        summon = new(this);
        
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

    public void OnAbilityClick(AbilityButton ab)
    {
        if (ab.owner.IsInGroup("P2")) return; 
        if (ab.owner.GetState() != CardStates.StatesEnum.onBoard) return; 
        if (ab.currentAbility.manaCost > _p1.manabar.currentMana) return; 
        _p1.manabar.SpendMana(ab.currentAbility.manaCost); 
        ab.currentAbility.Activate(ab.owner, _p1, _p2);
    } 

    public void Fight()
    {
        if (activePlayer == 1) { 
            fighting.Player1Fights();
            return; 
        }
        fighting.Player2Fights();
    }
    
}