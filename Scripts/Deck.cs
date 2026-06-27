using Godot;
using System;
using Godot.Collections;
using Godot.NativeInterop;

//TO DO: cambiare il tipo da Control a VboxContainer con distanza dei figli -10
public partial class Deck : Control
{
	public Godot.Collections.Array<Card> _deck = new Godot.Collections.Array<Card>();

	[Export] public bool isDeck, isTokensDeck, isRemovedDeck, isFusionsDeck;
	[Export] public PackedScene _cardScene;
	private Card tempCard;
		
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
		
		if(card.GetParent() != null) card.Reparent(this, false);
		else AddChild(card);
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

	public Card GenerateCard(string name, Vector2 stats, int sacrifices, string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.UpdateName(name);
		tempCard.UpdateStats(stats);
		tempCard.sacrificesNeeded = sacrifices;
		tempCard.AddToGroup(group);
		tempCard.UpdateStatus(GameManager.CardStates.inDeck);
		
		return tempCard;
	}
	
	public void InitTokensDeck()
	{
		if (!isTokensDeck) return;

		for (int i = 0; i <= 29; i++)
		{
			string playerGroup = "";
			if (IsInGroup("P1")) playerGroup = "P1";
			if(IsInGroup("P2"))  playerGroup = "P2";
			
			 tempCard = GenerateCard("Token", Vector2.One, 0, playerGroup);
			
			_deck.Add(tempCard);
			tempCard.Position += Vector2.Up * i/2;
			AddChild(tempCard);
		}
	}

	public void InitP1TestDeck()
	{
		if (!isDeck || !IsInGroup("P1")) return;
		
		for (int i = 0; i <= 7; i++)
		{
			for (int k = 0; k <= 1; k++)
			{
				if (i == 0) tempCard = GenerateCard("Lvl " + i, Vector2.Right, i, "P1");
				else tempCard = GenerateCard("Lvl " + i, Vector2.One * i, i, "P1");
				
				tempCard.Position += Vector2.Up * i/2;
				AddToDeck(tempCard);
			}
		}
		_deck.Shuffle();
	}
}
