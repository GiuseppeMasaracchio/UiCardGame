using Godot;
using System;
using System.Reflection.Metadata.Ecma335;

public partial class GameManager : Node2D
{
	public static GameManager Instance;
	public enum CardStates
	{
		inDeck,
		inHand,
		dragged,
		onBoard,
		removed,
		notSelectable,
		playable
	}

	private Card _selectedCard;
	private Slot _selectedSlot;
	private bool isDragging = false;

	private int sacrifices = 0;
	private bool isSummoning = false;

	private int activePlayer = 1;
	private Control _dragContainer;
	private bool hasDrawn = false;
	
	private Vector2 _mouseUiPos;
	private Vector2 dragOffset = new Vector2(65, 90);

	private Deck _p1Deck, _p1FusionsDeck, _p1RemovedDeck;
	private Deck _p2Deck, _p2FusionsDeck, _p2RemovedDeck;
	private Hand _p1Hand, _p2Hand;
	private SlotsContainer _p1Slots, _p2Slots;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		
		Input.MouseMode = Input.MouseModeEnum.Confined;
	}

	public override void _Process(double delta)
	{
		if(isDragging)
		{
			if(_selectedCard.GetCurrentStatus() != CardStates.dragged) _selectedCard.UpdateStatus(CardStates.dragged);
			
			_mouseUiPos = GetViewport().GetMousePosition() - dragOffset;
			_dragContainer?.SetGlobalPosition(_mouseUiPos);
		}
	}

	public override void _Input(InputEvent @event)
	{
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click")) CancelAction();
	}
	
	public void StartTurn()
	{
		int startingPlayer = GD.RandRange(1, 2);

		if (startingPlayer == 1)
		{
			hasDrawn = false;
			
		}

		if (startingPlayer == 2)
		{
			
		}
	}

	public void OnThisCardClick(Card c)
	{
		switch (c.GetCurrentStatus())
		{
			case CardStates.inHand:
				DragThisCard(c);
				break;
			
			case CardStates.onBoard:
				if (isSummoning) RemoveCard(c);
				else c.ActivateEffects();
				break;
		}
	}
	
	public void DragThisCard(Card c)
	{
		 _selectedCard = c;

		 if (c.IsInGroup("P1")) _p1Slots.MouseFilter = Control.MouseFilterEnum.Stop;
		 if(c.IsInGroup("P2")) _p2Slots.MouseFilter = Control.MouseFilterEnum.Stop;
		 
		_selectedCard.SetScale(Vector2.One * .9f);
		if(_dragContainer != null)
		{
			_selectedCard.SetPosition(Vector2.Zero);
			_selectedCard.Reparent(_dragContainer, false);
		}
		isDragging = true;
	}

	public void StartSummoning(SlotsContainer container)
	{
		if (_selectedCard == null) return;
		
		if (container.GetGroups()[0] != _selectedCard.GetGroups()[0]) return;
		if (_selectedCard.sacrificesNeeded > container.GetCreaturesCount()) return;
		if (_selectedCard.sacrificesNeeded > 0) isSummoning = true;
		
		container.MouseFilter = Control.MouseFilterEnum.Ignore;
	}

	private void StartSacrificing(int sacrificesNeeded)
	{
		isSummoning = true;
		sacrifices = sacrificesNeeded;
	}

	public void SummonInSlot(Slot s)
	{
		if (_selectedCard == null) return;
		isDragging = false;
		
		if (s.GetParent() == _p1Slots)
		{
			_selectedCard.Reparent(_p1Slots);
			_p1Slots._slots[_selectedCard.GetIndex()] = s;
			_p1Slots._slots[s.GetIndex()] = _selectedCard;
			_p1Slots.MoveChild(_selectedCard, s.GetIndex());
		}

		if (s.GetParent() == _p2Slots)
		{
			_selectedCard.Reparent(_p2Slots);
			_p1Slots.MoveChild(_selectedCard, s.GetIndex());
			_p2Slots._slots[s.GetIndex()] = _selectedCard;
		}
		
		s.SetVisible(false);
		_selectedCard = null;
	}

	public void RemoveCard(Card c)
	{
		if(c.IsInGroup("P1"))
		{
			c.Reparent(_p1RemovedDeck, false);
			_p1RemovedDeck.AddToDeck(c);
		}

		if (c.IsInGroup("P2"))
		{
			c.Reparent(_p2RemovedDeck, false);
			_p2RemovedDeck.AddToDeck(c);
		}

		if (isSummoning)
		{
			sacrifices--;
			if (sacrifices == 0) isSummoning = false;
		}
	}

	public void P1DrawsFromThisDeck(Deck deck)
	{
		if (activePlayer != 1) return;
		if (deck._deck.Count == 0) return;
		//if (hasDrawn) return;

		_selectedCard = deck.TakeFirst();
		AddToPlayer1Hand(_selectedCard);
		hasDrawn = true;
		
		_selectedCard = null;
	}

	public void P2DrawsFromThisDeck(Deck deck)
	{
		if (activePlayer != 2) return;
		if (deck._deck.Count == 0) return;
		if (hasDrawn) return;
		
		_selectedCard = deck.TakeFirst();
		AddToPlayer2Hand(_selectedCard);
		hasDrawn = true;
		
		_selectedCard = null;
	}

	public void AddToPlayer1Hand(Card c)
	{
		c.SetPosition(Vector2.Zero);
		c.SetScale(Vector2.One);
		c.UpdateStatus(CardStates.inHand);
		c.Reparent(_p1Hand, false);
	}

	public void AddToPlayer2Hand(Card c)
	{
		c.SetPosition(Vector2.Zero);
		c.SetScale(Vector2.One);
		c.UpdateStatus(CardStates.inHand);
		c.Reparent(_p2Hand, false);
	}
	
	//TEMP
	public void InitP1Deck()
	{
		for (int i = 0; i <= 7; i++)
		{
			for (int k = 0; k <= 1; k++)
			{
				Card tempCard;
				if (i == 0) tempCard = _p1Deck.GenerateCard("Lvl " + i, Vector2.Right, i, "P1");
				else tempCard = _p1Deck.GenerateCard("Lvl " + i, Vector2.One * i, i, "P1");
				
				_p1Deck.AddToDeck(tempCard);
			}
		}
		_p1Deck._deck.Shuffle();
	}
	

	public void InitDecks(Deck deck)
	{
		if (deck.IsInGroup("P1"))
		{
			if (deck.isDeck)
			{
				_p1Deck = deck;
				InitP1Deck();
			}
			if(deck.isFusionsDeck) _p1FusionsDeck = deck;
			if (deck.isRemovedDeck) _p2RemovedDeck = deck;
		}

		if (deck.IsInGroup("P2"))
		{
			if (deck.isDeck) _p2Deck = deck;
			if (deck.isFusionsDeck) _p2FusionsDeck = deck;
			if (deck.isRemovedDeck) _p2RemovedDeck = deck;
		}
	}

	public void CancelAction()
	{
		if(isDragging) StopDragging();

	}

	public void SelectCard(Card card)
	{
		if (_selectedCard != null) return;

		if (card.IsInGroup("P1") && card.sacrificesNeeded > _p1Slots.GetCreaturesCount()) return;
		if(card.IsInGroup("P2") && card.sacrificesNeeded > _p2Slots.GetCreaturesCount()) return;
		
		card.SetScale(Vector2.One * 1.3f);
		_selectedCard = card;
	}

	public void StopDragging()
	{
		if (!isDragging) return;
		
		isDragging = false;
		AddToPlayer1Hand(_selectedCard);
		_selectedCard = null;
	}

	public void InitSlotsContainer(SlotsContainer s)
	{
		if (s.IsInGroup("P1")) _p1Slots = s;
		if (s.IsInGroup("P2")) _p2Slots = s;
	}

	public void InitHand(Hand h)
	{
		if(h.IsInGroup("P1"))
		{
			_p1Hand = h;
			_p1Hand._slotsContainer = _p1Slots;
		}
		if(h.IsInGroup("P2"))
		{
			_p2Hand = h;
			_p2Hand._slotsContainer = _p2Slots;
		}
	}

	public void InitDragCotainer(DragContainer c)
	{
		_dragContainer = c;
	}
}
