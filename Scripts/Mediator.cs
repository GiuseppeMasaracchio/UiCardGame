using Godot;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Godot.Collections;

public partial class Mediator : Node2D
{
	public static Mediator Instance;
	
	private BoardReferences _boardReferences;
	
	private ScenesReferences _scenes = new();
	private AbilitiesRef _abilitiesRef = new();
	private CardSpawner _cardSpawner = new();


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
			_boardReferences.summoning.Cancel();
		}	
	}
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			if (c.IsInGroup("P2")) return;
			
			switch (c.GetState())
			{
				case CardStates.StatesEnum.inHand:
					_boardReferences.summoning.SetCreature(c);
					break;
				
				 case CardStates.StatesEnum.onBoard:
					if (_boardReferences.summoning.IsSummoning())
						_boardReferences.summoning.SacrificeCreature(c);
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			if(s.GetParent().IsInGroup("P2")) return;
			
			_boardReferences.summoning.SetSlot(s);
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

		public void OnAbilityIconClick(AbilityButton ab)
		{
			_boardReferences.OnAbilityClick(ab);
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
