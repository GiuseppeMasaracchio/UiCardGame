using Godot;

public partial class Mediator : Node2D
{
	public static Mediator Instance;
	
	private BoardReferences _boardReferences;
	
	private ScenesReferences _scenes = new ScenesReferences();
	private AbilitiesRef _abilitiesRef = new AbilitiesRef();
	private CardSpawner _cardSpawner = new CardSpawner();


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}
	
	public override void _Input(InputEvent @event)
	{
		//Provvisorio
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click"))
		{
			_boardReferences.SummonSystem.Cancel();
		}	
	}
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			if (c.IsInGroup("P2")) return;
			
			switch (c.GetState())
			{
				case CardStates.StatesEnum.inHand:
					_boardReferences.SummonSystem.SetCreature(c);
					break;
				
				 case CardStates.StatesEnum.onBoard:
					if(_boardReferences.SummonSystem.IsSummoning())
						_boardReferences.SummonSystem.SacrificeCreature(c);
					else 
					_boardReferences._cardDetails.OpenDetails(c); 
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			if(s.GetParent().IsInGroup("P2")) return;
			
			_boardReferences.SummonSystem.SetSlot(s);
		}

		public void OnDeckClick(Deck d)
		{
			if(d.GetParent().IsInGroup("P2")) return;
			
			_boardReferences.DrawFormDeck(d);
		}

		public void OnPassButtonClick()
		{
			_boardReferences.match.PassButtonPressed();
		}

		public void OnAbilityIconClick(AbilitiesRef.AbilityInfo ab)
		{
			if(_boardReferences._cardDetails.ActivateAbility(ab))
				_boardReferences._p1.manabar.SpendMana(ab.manaCost);
			//_boardReferences.OnAbilityClick(ab);
		}

		public void OnAbilityHovered(string abilityDescription)
		{
			_boardReferences._cardDetails.SetAbilityDescription(abilityDescription);
		}

		public void OnAbilityHoverStopped()
		{
			_boardReferences._cardDetails.ResetText();
		}
		
	#endregion
	public void GenerateCard(string name, int attack, int health, AbilitiesRef.AbilityID ability, string group)
	{
	}

	public void GetTutorialDeck(Deck d, string group)
	{
		_cardSpawner.GenerateTutorialsDeck(d, group);
	}

	public void GetTokensDeck(Deck d, string group)
	{
		_cardSpawner.GenerateTokensDeck(d, group);
	}

	public AbilityButton GetAbilityButton(AbilitiesRef.AbilityID id)
	{
		return _abilitiesRef.GetAbilityButton(id);
	}

	public AbilitiesRef.AbilityInfo GetAbilityInfo(AbilitiesRef.AbilityID id)
	{
		return _abilitiesRef.allAbliities[(int)id];
	}
	
	public void NewScene(ScenesReferences.ScenesID newId)
	{
		_scenes.ChangeScene(newId);
	}

	public void SetMatch(BoardReferences boardRef)
	{
		_boardReferences = boardRef;
	}

	public void EndMatch(string winner)
	{
		_boardReferences.match.End(winner);
	}
}
