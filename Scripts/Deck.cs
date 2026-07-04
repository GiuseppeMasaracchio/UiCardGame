using Godot;
using System;
using Godot.Collections;
using Godot.NativeInterop;

//TO DO: cambiare il tipo da Control a VboxContainer con distanza dei figli -10
public partial class Deck : Control
{
	public Godot.Collections.Array<Card> cardArray = new Godot.Collections.Array<Card>();

	[Export] public bool isDeck, isTokensDeck, isRemovedDeck, isFusionsDeck;
	[Export] public PackedScene _cardScene;
	private Card tempCard;
		
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		GameManager.Instance.SetDecks(this);
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left ||
			@event is InputEventScreenTouch st && st.Pressed)
		{
			GameManager.Instance.OnDeckClick(this);
		}
	}

	// public void AddToDeck(Card card)
	// { 
	// 	if (isRemovedDeck && _deck.Count > 9) return;
	// 	if (_deck.Count > 7) return;
	// 	if(isFusionsDeck && _deck.Count > 2) return;
	//
	// 	
	// 	_deck.Add(card);
	// 	card.UpdateStatus(GameManager.CardStates.inDeck);
	// 	if(!isRemovedDeck) card.ShowBack(true);
	// 	
	// 	if(card.GetParent() != null) card.Reparent(this, false);
	// 	else AddChild(card);
	// }
	//

	// public void RemoveFromDeck(Card card)
	// {
	// 	_deck.Remove(card);
	// }

	public Card TakeFirst()
	{
		var temp = cardArray[0];
		cardArray.RemoveAt(0);
		return temp;
	}

	public Card GenerateCard(string name, int attack, int health, int sacrifices, string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.UpdateName(name);
		tempCard.UpdateStats(attack, health);
		tempCard.sacrificesNeeded = sacrifices;
		tempCard.AddToGroup(group);
		
		return tempCard;
	}
	
	public void InitTokensDeck()
	{
		for (int i = 0; i <= 29; i++)
		{
			 tempCard = GenerateCard("Token", 0, 1, 0, GetGroups()[0]);
			 tempCard.isToken = true;
			 //tempCard.UpdateStatus(GameManager.CardStates.inDeck);
			 
			 cardArray.Add(tempCard);
			 tempCard.GetAdoptedFrom(this);
		}
	}

	public void InitTestDeck()
	{
		for (int i = 0; i <= 7; i++)
		{
			for (int k = 0; k <= 1; k++)
			{
				if (i == 0) tempCard = GenerateCard("Lvl " + i, 0, 1, i, GetGroups()[0]);
				else tempCard = GenerateCard("Lvl " + i, i, i, i, GetGroups()[0]);
				
				//tempCard.UpdateStatus(GameManager.CardStates.inDeck);
				
				cardArray.Add(tempCard);
				tempCard.GetAdoptedFrom(this);
			}
		}
		cardArray.Shuffle();
	}
}
