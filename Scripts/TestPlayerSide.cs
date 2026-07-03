using Godot;
using System;
using System.Collections.Generic;

public partial class TestPlayerSide : Control
{
	public Deck _tokensDeck, _deck, _removedDeck, _fusionsDeck;
	public Hand _hand;
	public Manabar _manabar;
	public SlotsContainer _slotsContainer;

	private Card _selectedCard;
	private Dictionary<int, Card> removeQueue = new Dictionary<int, Card>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		InitDecks();
		_hand = GetNode<Hand>("AspectRatioContainer/Hand");
		_manabar = GetNode<Manabar>("AspectRatioContainer/Manabar");
		_slotsContainer = GetNode<SlotsContainer>("AspectRatioContainer/SlotsContainer");
		
		//GameManager.Instance.SetPlayer(this)
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void PlayTurn()
	{
		Card cardToSummon = _hand.GetStrongestCard();

		if (cardToSummon == null) return;
		
		if (cardToSummon.sacrificesNeeded - _slotsContainer.GetCreaturesCount() > 1) 
			cardToSummon = _hand.GetAnotherCard(cardToSummon);

		//Se manca un solo sacrificio prendi ed evoca un token
		if(cardToSummon.sacrificesNeeded - _slotsContainer.GetCreaturesCount() == 1)
		{
			Card temp = _tokensDeck.TakeFirst();
			temp.Reparent(_hand);
			
			temp.Reparent(_slotsContainer.GetFirstEmptySlot());
		}
		
		//Sacrifica carte
		for(int i = 0; i < cardToSummon.sacrificesNeeded; i++)
		{
			RemoveCard(_slotsContainer.GetRandomCreature());
		}

		cardToSummon.Reparent(_slotsContainer.GetFirstEmptySlot());
	}

	public void OnCardclick(Card c)
	{
		switch (c.GetCurrentStatus())
		{
			case GameManager.CardStates.inHand:
				CardToSummon(c);
				break;
			
			case GameManager.CardStates.onBoard:
				if (_selectedCard == null) c.ActivateEffects();
				else SacrificeCard(c);
				break;
		}
	}

	private void CardToSummon(Card c)
	{
		if (c.sacrificesNeeded > _slotsContainer.GetCreaturesCount())
		{
			GameManager.Instance.PrintLabel("Mancano le creature\nda sacrificare", true);
			return;
		}
		
		_hand.CardSelected(c);
		if(c.sacrificesNeeded - removeQueue.Count == 0)
			GameManager.Instance.PrintLabel("Seleziona lo slot", true);
		else
			GameManager.Instance.PrintLabel("Mancano " + (c.sacrificesNeeded-removeQueue.Count) + " sacrifici", true);

		_selectedCard = c;
	}

	public void SlotToSummon(EmptySlot s)
	{
		if (_selectedCard == null) return; //Se non è stata selezionata una carta
		if (_selectedCard.sacrificesNeeded != removeQueue.Count) return; //Se non sono state sacrificate abbastanza carte
		if (s.GetChildCount() > 0) return; //Se c'è già una carta evocata
		
		_selectedCard.SetPosition(Vector2.Zero);
		_selectedCard.Reparent(s, false);
		_selectedCard.UpdateStatus(GameManager.CardStates.onBoard);

		_selectedCard = null;
		removeQueue.Clear();
	}

	public void StopSummoning()
	{
		if(_selectedCard == null) return;
		
		foreach (KeyValuePair<int, Card> kvp in removeQueue)
		{
			kvp.Value.Reparent(_slotsContainer.GetChildren()[kvp.Key]);
		}
		
		_hand.ShowHand(true);
		_selectedCard = null;
		removeQueue.Clear();
		
		GameManager.Instance.PrintLabel("", true);
	}

	private void SacrificeCard(Card c)
	{
		removeQueue.Add(c.GetParent().GetIndex(), c);
		RemoveCard(c);
		
		if(_selectedCard.sacrificesNeeded -  removeQueue.Count == 0)
			GameManager.Instance.PrintLabel("Seleziona lo slot", true);
		else
			GameManager.Instance.PrintLabel("Ancora " + (_selectedCard.sacrificesNeeded -  removeQueue.Count) + " sacrifici", true);
	}


	public void DrawFromDeck(Deck d)
	{
		_hand.AddThisCard(d.TakeFirst());
	}
	
	private void DrawStartingHand(){
		for(int i = 0; i < 4; i++)
			_hand.AddThisCard(_deck.TakeFirst());
	}

	public void RemoveCard(Card c)
	{
		if(c.isToken) c.SetVisible(false);
		c.Reparent(_removedDeck);
	}
	private void InitDecks()
	{
		_tokensDeck = GetNode<Deck>("AspectRatioContainer/TokensDeck");
		_tokensDeck.InitTokensDeck(GetGroups()[0]);
		_deck = GetNode<Deck>("AspectRatioContainer/Deck");
		_deck.InitTestDeck(GetGroups()[0]);
		_removedDeck = GetNode<Deck>("AspectRatioContainer/RemovedDeck");
		_fusionsDeck = GetNode<Deck>("AspectRatioContainer/FusionsDeck");
	}

	public void SetHand(Hand h)
	{
		_hand = h;
		DrawStartingHand();
	}
}
