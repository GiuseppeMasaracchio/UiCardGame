using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node2D
{
	public static GameManager Instance;
	public enum CardStates
	{
		inDeck,
		inHand,
		onBoard,
		removed
	}

	private Card _selectedCard;
	private Dictionary<Card, int> removedQueue = new Dictionary<Card, int>();

	private Godot.Collections.Array<int> attackers, defenders;


	private int activePlayer;
	private bool isStartingTurn = true;
	private bool hasDrawn = false;
	private Manabar _p1Manabar, _p2Manabar;
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;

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
	}

	public override void _Input(InputEvent @event)
	{
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click")) CancelAction();
	}
	

	public void OnThisCardClick(Card c)
	{
		switch (c.GetCurrentStatus())
		{
			case CardStates.inHand:
				SummonThisCard(c);
				break;
			
			case CardStates.onBoard:
				if (_selectedCard.sacrificesNeeded > 0) SacrificeThisCreature(c);
				else c.ActivateEffects();
				break;
		}
	}
	
	#region Summoning Mechanic
	public void SummonThisCard(Card c)
	{
		//Controllo esistenza dei sacrifici necessari P1
		if (c.IsInGroup("P1"))
		{
			if (c.sacrificesNeeded > _p1Slots.GetCreaturesCount())
			{
				_communicationLabel.UpdateText("Mancano le creature\nda sacrificare", true);
				return;
			}

			foreach (Node n in _p1Hand.GetChildren())
			{
				if (n.GetIndex() != c.GetIndex())
					((Control)n).SetVisible(false);
			}
		}

		//Controllo esistenza dei sacrifici necessari P2
		if (c.IsInGroup("P2"))
		{
			if (c.sacrificesNeeded > _p2Slots.GetCreaturesCount())
			{
				GD.Print("Mancano le creature da sacrificare");
				return;
			}

			foreach (Node n in _p2Hand.GetChildren())
			{
				if (n.GetIndex() != c.GetIndex())
					((Control)n).SetVisible(false);
			}
		}

		_selectedCard = c;
		if (_selectedCard.sacrificesNeeded - removedQueue.Count == 0) 
			_communicationLabel.UpdateText("Seleziona lo slot per evocare", true);
		else
			_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count).ToString() + " sacrifici", false);
	}


	public void SummonInThisSlot(Slot s)
	{
		if (_selectedCard == null) return;
		if (_selectedCard.sacrificesNeeded != removedQueue.Count) return;
		
		//Nascondere il resto delle carte in mano per evidenziare la carta selezionata P1
		if (s.GetParent() == _p1Slots)
		{
			_p1Slots.SwapSlotWithCard(s.GetIndex(), _selectedCard);
			
			foreach (Node c in _p1Hand.GetChildren())
				((Control)c).SetVisible(true);
		}

		//Nascondere il resto delle carte in mano per evidenziare la carta selezionata P2
		if (s.GetParent() == _p2Slots)
		{
			_p2Slots.SwapSlotWithCard(s.GetIndex(), _selectedCard);
			
			foreach(Node c in _p2Hand.GetChildren())
				((Control)c).SetVisible(true);
		}
		
		//Aggiunta della carta selezionata alla board
		_selectedCard.UpdateStatus(CardStates.onBoard);
		s.SetVisible(false);
		_selectedCard = null; 
		
		//Liberare la queue per altre evocazioni
		removedQueue.Clear();
		
		_communicationLabel.UpdateText("", true);
	}
	
	
	public void SacrificeThisCreature(Card c)
	{
		//coda nell'eventualità di cancellare l'azione
		removedQueue.Add(c, c.GetIndex());
		RemoveCard(c);
		_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count).ToString() + " sacrifici", false);
	}
	#endregion
	
	private void RemoveCard(Card c)
	{
		if(c.IsInGroup("P1"))
		{
			_p1Slots.SwapCardWithSlot(c.GetIndex());
			_p1RemovedDeck.AddToDeck(c);
		}
		if (c.IsInGroup("P2"))
		{
			_p2RemovedDeck.AddToDeck(c);
		}
	}

	public void DrawForTheTurn(Deck deck)
	{
		if (hasDrawn) return;
		
		if(deck.IsInGroup("P1") && activePlayer == 1) P1DrawsFromThisDeck(deck);
		if(activePlayer == 2) P2DrawsFromThisDeck(deck);
		
		_communicationLabel.UpdateText("Seleziona la carta da evocare", true);
		
		hasDrawn = false;
	}

	public void P1DrawsFromThisDeck(Deck deck)
	{
		if (deck._deck.Count == 0) return;
		if(removedQueue.Count > 0) return;
		
		
		_selectedCard = deck.TakeFirst();
		AddToPlayer1Hand(_selectedCard);
		hasDrawn = true;
		
		_selectedCard = null;
	}

	public void P2DrawsFromThisDeck(Deck deck)
	{
		if (deck._deck.Count == 0) return;
		if (removedQueue.Count > 0) return;
		
		_selectedCard = deck.TakeFirst();
		AddToPlayer2Hand(_selectedCard);
		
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
	
	public void CancelAction()
	{
		if (_selectedCard == null) return;
		
		//Ri-aggiunta delle carte sacrificate
		foreach (KeyValuePair<Card, int> kvp in removedQueue)
		{
			if(kvp.Key.IsInGroup("P1"))
			{
				_p1Slots.SwapSlotWithCard(kvp.Value, kvp.Key);
				
			}

			if (kvp.Key.IsInGroup("P2"))
			{
				_p2Slots.SwapSlotWithCard(kvp.Value, kvp.Key);
			}
		}

		//Ri-mostra la mano
		if (_selectedCard.IsInGroup("P1"))
		{
			foreach(Node c in _p1Hand.GetChildren())
				((Control)c).SetVisible(true);
		}

		if (_selectedCard.IsInGroup("P2"))
		{
			foreach(Node c in _p2Hand.GetChildren())
				((Control)c).SetVisible(true);
		}
		
		_selectedCard = null;
	}
	
	#region TurnMechanics
	public void StartGame()
	{
		activePlayer = GD.RandRange(1, 2);


		
	}

	private void ChangeTurn()
	{
		if(isStartingTurn) isStartingTurn = false; //Segnala fine del primo turno (per potere attaccare)
		
		_communicationLabel.UpdateText("Seleziona il mazzo da cui pescare", false);
		
		if (activePlayer == 1)
		{
			hasDrawn = false;
			_p1Manabar.AddMana();
		}

		if (activePlayer == 2)
		{
			_p2Manabar.AddMana();
			
		}
	}
	
	private void Battle()
	{
		if (activePlayer == 1)
		{
			attackers = _p1Slots.GetAttacks();
			defenders = _p2Slots.GetHealthPoints();
			
			for(int i = 0; i <= _p1Slots._slots.Length; i++)
			{
				if(defenders[i] == 0) GoFace(2, attackers[i]);
				else defenders[i] -= attackers[i];
				if(_p2Slots._slots[i] is Card && defenders[i] <= 0) RemoveCard(_p2Slots._slots[i] as Card);
			}
		}

		if (activePlayer == 2)
		{
			attackers = _p2Slots.GetAttacks();
			defenders = _p1Slots.GetHealthPoints();

			for (int i = 0; i <= _p2Slots._slots.Length; i++)
			{
				if(defenders[i] == 0) GoFace(2, attackers[i]);
				else defenders[i] -= attackers[i];
				if(_p1Slots._slots[i] is Card && defenders[i] <= 0) RemoveCard(_p1Slots._slots[i] as Card);
			}
		}
	}

	private void GoFace(int playerId, int dmg)
	{
		
	}

	public void EndTurn()
	{
		if (_selectedCard != null) return;

		Battle();

		activePlayer = (activePlayer == 1) ? activePlayer + 1 : activePlayer - 1;
		
		ChangeTurn();
	}
	#endregion

	#region InitMethods
		public void InitDecks(Deck deck)
		{
			if (deck.IsInGroup("P1"))
			{
				if (deck.isDeck)
				{
					_p1Deck = deck;
					_p1Deck.InitP1TestDeck();
				}
				if(deck.isFusionsDeck) _p1FusionsDeck = deck;
				if (deck.isRemovedDeck) _p1RemovedDeck = deck;
			}

			if (deck.IsInGroup("P2"))
			{
				if (deck.isDeck) _p2Deck = deck;
				if (deck.isFusionsDeck) _p2FusionsDeck = deck;
				if (deck.isRemovedDeck) _p2RemovedDeck = deck;
			}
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
				for (int i = 0; i <= 3; i++)
					P1DrawsFromThisDeck(_p1Deck);
			}
			if(h.IsInGroup("P2"))
			{
				_p2Hand = h;
				for (int i = 0; i <= 3; i++)
					P2DrawsFromThisDeck(_p2Deck);
			}
		}

		public void InitManabar(Manabar mb)
		{
			if(mb.IsInGroup("P1")) _p1Manabar = mb;
			if(mb.IsInGroup("P2")) _p2Manabar = mb;
		}

		public void InitHealthbar(Healthbar hb)
		{
			_healthbar = hb;
		}

		public void InitCommunicationLabel(CommunicationLabel cl)
		{
			_communicationLabel = cl;
		}
	#endregion
}
