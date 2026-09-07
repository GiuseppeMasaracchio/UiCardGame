using Godot;
using System;

public partial class Card : Control
{
	[Export] private NinePatchRect _highlightFrame;
	[Export] private NinePatchRect _cardBack;
	
	[Export] private Label _nameLabel;

	[ExportGroup("AdditionalScripts")]
	[Export] public CardBody body;
	[Export] private CardStates state;
	
	
	public bool isToken = false;

	public override void _GuiInput(InputEvent @event)
	{
		if(@event is InputEventMouseButton mb 
		   && mb.Pressed 
		   && mb.ButtonIndex == MouseButton.Left)
		{ 
			Mediator.Instance.OnCardClick(this);
		}
	}
	
	public void SetCreaturesName(string newName)
	{
		Name = newName;
		_nameLabel.Text = newName;
	}
	
	private void SetState(CardStates.StatesEnum newState)
	{
		state.Update(newState);
		//Provvisorio
		body.SetAbilitiesButtonsInteractable(false);
	
		if (newState is CardStates.StatesEnum.removed 
		    or CardStates.StatesEnum.inDeck)
			MouseFilter = MouseFilterEnum.Pass;
			
			
		if(newState is CardStates.StatesEnum.inHand 
		   or CardStates.StatesEnum.onBoard)
			MouseFilter = MouseFilterEnum.Stop;
		
		if(newState is CardStates.StatesEnum.inDetailsModal)
			body.SetAbilitiesButtonsInteractable(true);
	}
	
	public CardStates.StatesEnum GetState()
	{
		return state.CurrentState;
	}

	public void ShowBack(bool b)
	{
		_cardBack?.SetVisible(b);
	}

	public void Highlighted(bool b)
	{
		_highlightFrame.SetVisible(b);
	}

	public void GetAdoptedFrom<T>(T toBeParent)
	{
		if (toBeParent is not Node temp) return;
		
		switch (toBeParent)
		{
			case Hand:
				SetState(CardStates.StatesEnum.inHand);
				break;
			
			case EmptySlot e:
				SetState(CardStates.StatesEnum.onBoard);
				break;
			
			case Deck d:
				if(d.type == Deck.DeckTypes.removed)
				{
					body.Reset();
					body.SetStats(body.currentStats.X,  body.currentStats.Y);
					SetState(CardStates.StatesEnum.removed);
					break;
				}
				SetState(CardStates.StatesEnum.inDeck);
				ShowBack(true);
				break;
		}
		
		if(GetParent() != null) Reparent(temp, false); 
		else temp.AddChild(this);
		SetPosition(Vector2.Zero);
	}
}