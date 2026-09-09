using Godot;

public partial class CardDetails : NinePatchRect
{
	[Export] private Control _cardPos;
	
	[Export] private Label _abilityDetailLabel;
	[Export] private Button _closeButton;

	private Card _currentCard;
	private EmptySlot _boardSlot;
	private BoardReferences _boardRef;
	
	public override void _Ready()
	{
		_closeButton.Pressed += CloseDetails;
	}

	public void SetBoardReference(BoardReferences boardRef)
	{
		_boardRef = boardRef;
	}

	public bool ActivateAbility(AbilitiesRef.AbilityInfo ability)
	{
		if (_boardRef._p1.manabar.currentMana < ability.manaCost)
		{
			_abilityDetailLabel.Text += "\nNot enough mana";
			return false;
		}

		if (_currentCard == null) return false;
		ability.Activate(_currentCard, _boardRef._p1, _boardRef._p2);
		return true;
	}

	public Card GetGiantCard()
	{
		return _currentCard;
	}

	private void CloseDetails()
	{
		_currentCard.SetScale(Vector2.One);
		_currentCard.GetAdoptedFrom(_boardSlot);
		
		foreach(Node n in _currentCard.body._abilitiesContainer.GetChildren())
			((AbilityButton)n).SetSelectable(false);

		_currentCard = null;
		SetVisible(false);
	}

	public void OpenDetails(Card c)
	{
		if(c == null 
		   || c.body._abilitiesContainer.GetChildCount() == 0) return;
		
		_boardSlot = c.GetParent<EmptySlot>();
		
		c.SetScale(Vector2.One * 5);
		c.GetAdoptedFrom(_cardPos);
		
		foreach(Node n in c.body._abilitiesContainer.GetChildren())
			((AbilityButton)n).SetSelectable(true);

		_currentCard = c;
		SetVisible(true);
	}
	
	public void SetAbilityDescription(string description)
	{
		_abilityDetailLabel.Text = description;
	}
	
	public void ResetText()
	{
		_abilityDetailLabel.Text = "Select an ability";
	}
}
