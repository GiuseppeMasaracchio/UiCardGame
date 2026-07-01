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


	private int activePlayer = 1;
	private bool isStartingTurn = true;
	private bool hasDrawn = false;
	private Manabar _p1Manabar, _p2Manabar;
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;

	private Deck _p1Deck, _p1FusionsDeck, _p1RemovedDeck;
	private Deck _p2Deck, _p2FusionsDeck, _p2RemovedDeck;
	private Hand _p1Hand, _p2Hand;
	private SlotsContainer _p1Slots, _p2Slots;


	private int testIndex = 0;
	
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

		if (Input.IsPhysicalKeyPressed(Key.A))
		{
			//Test summon P2
			var testCard = _p2Hand.GetChild(0) as Card;
			
			testCard.SetPosition(Vector2.Zero);
			testCard.ShowBack(false);
			testCard.Reparent(_p2Slots.GetChildren()[testIndex], false);
			
			testIndex++;
		}
	}
	

	public void OnThisCardClick(Card c)
	{
		if (!hasDrawn) return;
		
		switch (c.GetCurrentStatus())
		{
			case CardStates.inHand:
				SummonThisCard(c);
				break;
			
			case CardStates.onBoard:
				if(_selectedCard == null) c.ActivateEffects();
				if (_selectedCard != null && _selectedCard.sacrificesNeeded > 0) SacrificeThisCreature(c);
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

			_p1Hand.CardSelected(c);
		}

		//Controllo esistenza dei sacrifici necessari P2
		if (c.IsInGroup("P2"))
		{
			if (c.sacrificesNeeded > _p2Slots.GetCreaturesCount())
			{
				GD.Print("Mancano le creature da sacrificare", true);
				return;
			}

			_p2Hand.CardSelected(c);
		}

		_selectedCard = c;
		if (_selectedCard.sacrificesNeeded - removedQueue.Count == 0) 
			_communicationLabel.UpdateText("Seleziona lo slot per evocare", true);
		else
			_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count).ToString() + " sacrifici", false);
	}

	public void TrySummonInThisSlot(EmptySlot s)
	{
		if (_selectedCard == null) return; //se non c'è la carta
		if(_selectedCard.sacrificesNeeded != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
		if (s.GetParent().GetGroups()[0] != _selectedCard.GetGroups()[0]) return; //Se non è dello stesso gruppo
		
		//Carta reparentata allo slot
		_selectedCard.SetPosition(Vector2.Zero);
		_selectedCard.Reparent(s, false);
		_selectedCard.UpdateStatus(CardStates.onBoard);
		
		//Ri-mostra la mano
		if(_selectedCard.IsInGroup("P1")) _p1Hand.ShowHand(true);
		if(_selectedCard.IsInGroup("P2")) _p2Hand.ShowHand(true);
		
		//Liberare le variabili per una nuova evocazione
		_selectedCard = null;
		removedQueue.Clear();
	}
	
	public void SacrificeThisCreature(Card c)
	{
		removedQueue.Add(c, c.GetIndex());	//coda nell'eventualità di cancellare l'evocazione
		RemoveCard(c);
		
		if(_selectedCard.sacrificesNeeded - removedQueue.Count > 0)
			_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count).ToString() + " sacrifici", false);
		else _communicationLabel.UpdateText("Seleziona lo slot", true);
	}
#endregion
	public void RemoveCard(Card c)
	{
		if (c.isToken)
		{
			c.QueueFree();
			return;
		}
		
		if(c.IsInGroup("P1")) _p1RemovedDeck.AddToDeck(c);
		if(c.IsInGroup("P2")) _p2RemovedDeck.AddToDeck(c);
	}

	
	public void OnDeckClick(Deck deck)
	{
		if (hasDrawn) return;
		
		DrawFromThisDeck(deck);
		
		_communicationLabel.UpdateText("Seleziona la carta da evocare", true);
		
		hasDrawn = true;
	}
	
	public void DrawFromThisDeck(Deck deck)
	{
		if (deck._deck.Count <= 0) return;
		if (removedQueue.Count > 0) return;
		if (deck.isRemovedDeck) return;

		_selectedCard = deck.TakeFirst();
		
		if(deck.IsInGroup("P1")) _p1Hand.AddThisCard(_selectedCard);
		if(deck.IsInGroup("P2")) _p2Hand.AddThisCard(_selectedCard);

		_selectedCard = null;
	}
	

	public void CancelAction()
	{
		if (_selectedCard == null) return;
		
		//Ri-aggiunta delle carte sacrificate
		foreach (KeyValuePair<Card, int> kvp in removedQueue)
		{
			if(kvp.Key.IsInGroup("P1")) kvp.Key.Reparent(_p1Slots.GetChildren()[kvp.Value], false);
			if (kvp.Key.IsInGroup("P2")) kvp.Key.Reparent(_p2Slots.GetChildren()[kvp.Value], false);
		}

		//Ri-mostra la mano
		if (_selectedCard.IsInGroup("P1")) _p1Hand.ShowHand(true);
		if (_selectedCard.IsInGroup("P2")) _p2Hand.ShowHand(true);
		
		_selectedCard = null;
		_communicationLabel.UpdateText("", true);
	}
	
#region TurnMechanics
	public void StartGame()
	{
		activePlayer = GD.RandRange(1, 2);


		
	}
	
	public void EndTurn()
	{
		if (_selectedCard != null || !hasDrawn) return;

		if(!isStartingTurn)	Battle();

		ChangeActivePlayer();
	}

	private void ChangeActivePlayer()
	{
		activePlayer = (activePlayer == 1) ? 2 :  1;
		if (isStartingTurn) isStartingTurn = false;
		
		if(activePlayer == 1) _p1Manabar.AddMana();
		else _p2Manabar.AddMana();
		
		_communicationLabel.UpdateText("Seleziona il mazzo da cui pescare", false);
		hasDrawn = false;
	}
	

	public void Battle()
	{
		int playerToAttack = (activePlayer == 1) ? 2 : 1;
		Card attacker, defender;

		for (int i = 0; i < 5; i++)
		{
			attacker = (activePlayer == 1) ? _p1Slots?.GetChildren()[i].GetChildOrNull<Card>(0) : _p2Slots?.GetChildren()[i].GetChildOrNull<Card>(0);
			defender = (activePlayer == 1) ? _p2Slots?.GetChildren()[i].GetChildOrNull<Card>(0) : _p1Slots?.GetChildren()[i].GetChildOrNull<Card>(0);

			//Se manca la carta passa avanti
			if (attacker == null) continue;
			
			//TO DO: Scelta della carta d'attaccare

			if (defender != null)
			{
				//Combattimento effettivo
				if (defender.GetHealth() - attacker.GetAttack() > 0)
				{
					Vector2 newStats = new Vector2(defender.GetAttack(), defender.GetHealth() - attacker.GetAttack());
					defender.UpdateStats(newStats);
				}
				else RemoveCard(defender);
			}
			//Go face
			else _healthbar.AttackPlayer(playerToAttack, attacker.GetAttack());
		}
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
					_p1Deck.InitTestDeck();
				}
				if(deck.isFusionsDeck) _p1FusionsDeck = deck;
				if (deck.isRemovedDeck) _p1RemovedDeck = deck;
			}

			if (deck.IsInGroup("P2"))
			{
				if (deck.isDeck)
				{
					_p2Deck = deck;
					_p2Deck.InitTestDeck();
				}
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
					DrawFromThisDeck(_p1Deck);
			}
			if(h.IsInGroup("P2"))
			{
				_p2Hand = h;
				for (int i = 0; i <= 3; i++)
					DrawFromThisDeck(_p2Deck);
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
