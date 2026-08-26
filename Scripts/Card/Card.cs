using Godot;
using System;

public partial class Card : Control
{
	public int boardIndex;
	[Export] private NinePatchRect _highlightFrame;
	[Export] private NinePatchRect _cardBack;
	
	[Export] private Label _nameLabel;

	[ExportGroup("AdditionalScripts")]
	[Export] public CardBody body;
	[Export] public CardStates state;
	
	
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
	
	private void UpdateCondition(CardStates.StatesEnum newState)
	{
		state.Update(newState);
	
		if (newState is CardStates.StatesEnum.removed 
		    or CardStates.StatesEnum.inDeck)
			MouseFilter = MouseFilterEnum.Ignore;
			
			
		if(newState is CardStates.StatesEnum.inHand 
		   or CardStates.StatesEnum.onBoard)
			MouseFilter = MouseFilterEnum.Stop;
	}
	
	public void UpdateName(string newName)
	{
		Name = newName;
		_nameLabel.Text = newName;
	}
	
	public CardStates.StatesEnum GetCurrentCondition()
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
		switch (toBeParent)
		{
			case Hand:
				UpdateCondition(CardStates.StatesEnum.inHand);
				break;
			
			case EmptySlot e:
				UpdateCondition(CardStates.StatesEnum.onBoard);
				boardIndex = e.GetIndex();
				break;
			
			case Deck d:
				if(d.type == Deck.DeckTypes.removed)
				{
					body.Reset();
					body.SetStats(body.currentStats.X,  body.currentStats.Y);
					UpdateCondition(CardStates.StatesEnum.removed);
					break;
				}
				UpdateCondition(CardStates.StatesEnum.inDeck);
				ShowBack(true);
				break;
		}
		if (toBeParent is not Node temp) return;
		
		if(GetParent() != null) Reparent(temp, false); 
		else temp.AddChild(this);
		SetPosition(Vector2.Zero);
	}
}