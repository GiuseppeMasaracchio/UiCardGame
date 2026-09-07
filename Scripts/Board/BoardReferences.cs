using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial  class BoardReferences : Node 
{
	[Export] public PlayerReferences _p1, _p2;
	
	[ExportGroup("UI")]
	[Export] protected Healthbar _healthbar;
	[Export] protected PassButton _passButton;
	[Export] protected CommunicationLabel _communicationLabel;

	[ExportGroup("AdditionalScripts")] 
	[Export] public Match match;
	[Export] public Summoning summoning;
	[Export] public Fighting fighting;
	
	
	protected Card _creatureToSummon = null;
	protected Dictionary<Card, int> removedCreaturesQueue = new();

	protected int _aP = 0;
	protected int activePlayer
	{
		get => _aP;
		set
		{
			if (_aP == value) return;
			_aP = value;
			match.OnActivePlayerChange();
		}
	}
	protected bool hasP1Drawn = false;
	protected bool canAttack = false;


	public override void _Ready()
	{
		Mediator.Instance.SetMatch(this);
		match.Start();
	}
	
	public void DrawFormDeck(Deck d)
	{
		if (activePlayer != 1 
		    || d.GetParent().IsInGroup("P2")) return;
		
		if (removedCreaturesQueue.Count != 0
		    || hasP1Drawn) return;

		if (d.GetChildCount() == 0)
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

	protected Card attacker, defender;
	protected void Fight()
	{
		if (activePlayer == 1)
		{
			fighting.Player1Fights();
			return;
		}
		fighting.Player2Fights();
	}

		
}
