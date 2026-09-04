using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot.Collections;

public partial class Mediator : Node2D
{
	public static Mediator Instance;
	
	private BoardReferences _boardReferences;
	
	private ScenesReferences _scenes = new();
	private AbilitiesRef _abilitiesRef = new();
	private CardSpawner _cardSpawner = new();

	private Card _toActivate;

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
			_boardReferences.CancelSummoning();
		}	
	}
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			switch (c.GetState())
			{
				case CardStates.StatesEnum.inHand:
					_boardReferences.SetCreatureToSummon(c);
					break;
				
				 case CardStates.StatesEnum.onBoard:
					if (_boardReferences.IsSummoning())
						_boardReferences.SacrificeCreature(c);
					else 
					_toActivate = c;
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			_boardReferences.SetSlotToSummon(s);
		}

		public void OnDeckClick(Deck d)
		{
			_boardReferences.DrawFormDeck(d);
		}

		public void OnPassButtonClick()
		{
			_boardReferences.PassTurn();
		}

		public void OnAbilityIconClick(AbilityIcon ab)
		{
			ab.currentAbility.Activate(_toActivate, _boardReferences._p1, _boardReferences._p2);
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

	public AbilityIcon GetAbilityIcon(AbilitiesRef.AbilityID id)
	{
		return _abilitiesRef.GetIcon(id);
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
	private List<string> hintList = new List<string>();
	public void PrintNewHint(string newHint)
	{
		if(newHint != null) hintList.Add(newHint);
		if (hintList.Count <= 0) return;
		
		_boardReferences._communicationLabel.AddHint(hintList[0]);
		hintList.RemoveAt(0);
	}
}
