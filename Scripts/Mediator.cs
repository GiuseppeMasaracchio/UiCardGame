using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class Mediator : Node2D
{
	public static Mediator Instance;
	private BoardReferences _boardReferences;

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
			switch (c.GetCurrentCondition())
			{
				case CardStates.StatesEnum.inHand:
					_boardReferences.SetCreatureToSummon(c);
					break;
				
				 case CardStates.StatesEnum.onBoard:
					if (_boardReferences.IsSummoning())
						_boardReferences.SacrificeCreature(c);
					//else c.ActivateAbility();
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
	#endregion
	
	private List<string> hintList = new List<string>();
	public void PrintNewHint(string newHint)
	{
		if(newHint != null) hintList.Add(newHint);
		if (hintList.Count <= 0) return;
		
		_boardReferences._communicationLabel.AddHint(hintList[0]);
		hintList.RemoveAt(0);
	}
}
