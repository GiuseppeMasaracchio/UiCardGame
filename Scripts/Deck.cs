using Godot;
using System;
using Godot.Collections;
using Godot.NativeInterop;

public partial class Deck : Control
{
	public Godot.Collections.Array<Card> _deck = new Godot.Collections.Array<Card>();

	[Export] public bool isDeck, isTokensDeck, isRemovedDeck, isFusionsDeck;
	[Export] public PackedScene _cardScene;
		
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		InitTokensDeck();

		GameManager.Instance.InitDecks(this);
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (IsInGroup("P2")) return;

		if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left ||
			@event is InputEventScreenTouch st && st.Pressed)
		{
			GameManager.Instance.P1DrawsFromThisDeck(this);
			if(isRemovedDeck) GD.Print("Le carte rimosse sono: " + _deck);
		}
	}

	public void AddToDeck(Card card)
	{ 
		if (isRemovedDeck && _deck.Count >= 9) return;
		if (_deck.Count >= 7) return;
		if(isFusionsDeck && _deck.Count >= 2) return;
		
		
		_deck.Add(card);
		card.UpdateStatus(GameManager.CardStates.inDeck);
		card.SetPosition(Vector2.Zero);
		
		if(card.GetParent() != null) card.Reparent(this, false);
		else AddChild(card);
	}
	
	public Card GenerateCard(string name, Vector2 stats, int sacrifices, string group)
	{
		Card tempCard = _cardScene.Instantiate<Card>();
		tempCard.UpdateName(name);
		tempCard.UpdateStats(stats);
		tempCard.sacrificesNeeded = sacrifices;
		tempCard.AddToGroup(group);

		return tempCard;
	}

	public void RemoveFromDeck(Card card)
	{
		_deck.Remove(card);
	}

	public Card TakeFirst()
	{
		var temp = _deck[0];
		_deck.RemoveAt(0);
		return temp;
	}

	public void InitTokensDeck()
	{
		if (!isTokensDeck) return;

		for (int i = 0; i <= 29; i++)
		{
			Card tempCard = _cardScene.Instantiate<Card>();
			
			tempCard.UpdateStats(Vector2.One);
			if(IsInGroup("P1")) tempCard.AddToGroup("P1");
			if(IsInGroup("P2")) tempCard.AddToGroup("P2");
			tempCard.UpdateName("Token");
			tempCard.UpdateStatus(GameManager.CardStates.inDeck);
			tempCard.sacrificesNeeded = 0;
			
			_deck.Add(tempCard);
			tempCard.Position += Vector2.Up * i/2;
			AddChild(tempCard);
		}
	}
}
