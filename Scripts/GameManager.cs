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


	private int activePlayer = 0;
	private bool isFirstTurn = true;
	private bool hasDrawn = false;
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;

	private TestPlayerSide _p1 = new TestPlayerSide(), _p2 = new TestPlayerSide();

	private int testIndex = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		
		Input.MouseMode = Input.MouseModeEnum.Confined;
	}

	public override void _Process(double delta)
	{
		if (isFirstTurn)
		{
			if (_p1 == null || _p2 == null) return;
			_p1.BeginTurn(isFirstTurn);
			_p2.BeginTurn(isFirstTurn);
			
			isFirstTurn = false;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click")) CancelAction();

		if (Input.IsPhysicalKeyPressed(Key.A))
		{
			//Test summon P2
			var testCard = _p2._hand.GetChild(0) as Card;
			
			testCard?.SetPosition(Vector2.Zero);
			testCard?.ShowBack(false);
			testCard?.Reparent(_p2._slotsContainer.GetChildren()[testIndex], false);
			
			testIndex++;
		}

		if (Input.IsPhysicalKeyPressed(Key.S))
		{
			_p2._deck.TakeFirst().GetAdoptedFrom(_p2._hand);
		}
		
	}
	
	public void OnThisCardClick(Card c)
	{
		if (c.IsInGroup("P2")) return;
		
		if (!hasDrawn) return;
		
		switch (c.GetCurrentStatus())
		{
			case CardStates.inHand:
				SelectCreature(c);
				break;
			
			case CardStates.onBoard:
				if(_selectedCard == null) c.ActivateEffects();
				
				if (_selectedCard != null 
				    && _selectedCard.sacrificesNeeded > 0) SacrificeCreature(c);
				break;
		}
	}
	
	public void OnSlotClick(EmptySlot s)
	{
		if (IsInGroup("P2")) return;
		if (_selectedCard == null) return; //se non c'è la carta
		if(_selectedCard.sacrificesNeeded != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
		
		//Carta reparentata allo slot
		s.SummonThisCreature(_selectedCard);
		
		//Ri-mostra la mano
		if(_selectedCard.IsInGroup("P1")) _p1._hand.ShowHand(true);
		if(_selectedCard.IsInGroup("P2")) _p2._hand.ShowHand(true);
		
		//Liberare le variabili per una nuova evocazione
		_selectedCard = null;
		removedQueue.Clear();
	}

	public void OnDeckClick(Deck deck)
	{
		if (IsInGroup("P2")) return;
		
		//if (hasDrawn) return;
		
		DrawFromThisDeck(deck);
		
		_communicationLabel.UpdateText("Seleziona la carta da evocare", true);
		
		hasDrawn = true;
	}
	
#region Summoning Mechanic
	public void SelectCreature(Card c)
	{
		if (c.sacrificesNeeded > _p1._slotsContainer.GetCreaturesCount2()) //Esci se non ci sono i sacrifici
		{
			_communicationLabel.UpdateText("Mancano le creature\nda sacrificare", true);
			return;
		}

		_p1._hand.HighlightCard(c); 

		if (c.sacrificesNeeded - removedQueue.Count == 0) 
			_communicationLabel.UpdateText("Seleziona lo slot per evocare", true);
		else
			_communicationLabel.UpdateText("Sacrifica " + (c.sacrificesNeeded - removedQueue.Count), false);
		
		_selectedCard = c;
	}

	
	public void SacrificeCreature(Card c)
	{
		removedQueue.Add(c, c.GetParent().GetIndex());	//coda nell'eventualità di cancellare l'evocazione
		
		if(c.IsInGroup("P1")) c.GetAdoptedFrom(_p1._removedDeck);
		if(c.IsInGroup("P2")) c.GetAdoptedFrom(_p2._removedDeck);
		
		if(_selectedCard.sacrificesNeeded - removedQueue.Count > 0)
			_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count) + " sacrifici", false);
		else _communicationLabel.UpdateText("Seleziona lo slot", true);
	}
#endregion
	public void DrawFromThisDeck(Deck deck)
	{
		if (deck.isRemovedDeck) return;
		if (deck.cardArray.Count <= 0)
		{
			_communicationLabel.UpdateText("Non ci sono carte nel mazzo", true);
			return;
		}
		
		if (removedQueue.Count > 0) return;

		
		_selectedCard = deck.TakeFirst();
		if(deck.IsInGroup("P1")) _selectedCard.GetAdoptedFrom(_p1._hand);
		if(deck.IsInGroup("P2")) _selectedCard.GetAdoptedFrom(_p2._hand);
		_selectedCard = null;
	}
	

	public void CancelAction()
	{
		if (_selectedCard == null) return;
		
		//Ri-aggiunta delle carte sacrificate
		foreach (KeyValuePair<Card, int> kvp in removedQueue)
		{
			if(kvp.Key.isToken) kvp.Key.SetVisible(true);
			if(kvp.Key.IsInGroup("P1")) kvp.Key.Reparent(_p1._slotsContainer.GetChildren()[kvp.Value], false);
			if (kvp.Key.IsInGroup("P2")) kvp.Key.Reparent(_p2._slotsContainer.GetChildren()[kvp.Value], false);
		}

		//Ri-mostra la mano
		if (_selectedCard.IsInGroup("P1")) _p1._hand.ShowHand(true);
		if (_selectedCard.IsInGroup("P2")) _p2._hand.ShowHand(true);
		
		_selectedCard = null;
		removedQueue.Clear();
		_communicationLabel.UpdateText("", true);
	}
	
#region TurnMechanics
	public void StartGame()
	{
		activePlayer = GD.RandRange(1, 2);

		_communicationLabel.UpdateText((activePlayer == 1) ? "Pesca da un mazzo" : "Tocca al Player 2", false);
		if (activePlayer == 1)
		{
			_p1.BeginTurn(isFirstTurn);
		}
	}
	
	public void EndTurn()
	{
		if (_selectedCard != null || !hasDrawn) return;

		if(!isFirstTurn)	Battle();

	}
	
	public void Battle()
	{
		int playerToAttack =  (activePlayer == 1) ? 2 : 1;
		Godot.Collections.Array<Node> attackerSlots = null, defenderSlots = null;
		Card attacker = null, defender = null;
		
		attackerSlots = (activePlayer == 1) ? _p1._slotsContainer.GetChildren() : _p2._slotsContainer.GetChildren();
		defenderSlots = (activePlayer == 1) ? _p2._slotsContainer.GetChildren() : _p1._slotsContainer.GetChildren();

		for (int i = 0; i < 5; i++)
		{
			attacker = attackerSlots[i].GetChildOrNull<Card>(0);
			defender = defenderSlots[^(i+1)].GetChildOrNull<Card>(0); //Ordine inverso perché la board è specchiata

			if (attacker == null) continue;
			
			if(defender == null)
			{
				_healthbar.AttackPlayer(playerToAttack, attacker.GetAttack());
				continue;
			}

			if (defender.GetHealth() - attacker.GetAttack() <= 0)
			{
				if(defender.IsInGroup("P1")) defender.GetAdoptedFrom(_p1._removedDeck);
				if(defender.IsInGroup("P2")) defender.GetAdoptedFrom(_p2._removedDeck);
				continue;
			}
			
			defender.UpdateStats(defender.GetAttack(), defender.GetHealth() - attacker.GetAttack() );
		}
	}
#endregion

#region InitMethods
		public void SetDecks(Deck deck)
		{
			if (deck.IsInGroup("P1"))
			{
				if (deck.isTokensDeck)
				{
					deck.InitTokensDeck();
					_p1._tokensDeck = deck;
				}
				if (deck.isDeck)
				{
					deck.InitTestDeck();
					_p1._deck = deck;
				}
				if(deck.isFusionsDeck) _p1._fusionsDeck = deck;
				if (deck.isRemovedDeck) _p1._removedDeck = deck;
			}

			if (deck.IsInGroup("P2"))
			{
				if(deck.isTokensDeck)
				{
					deck.InitTokensDeck();
					_p2._tokensDeck = deck;
				}
				if (deck.isDeck)
				{
					deck.InitTestDeck();
					_p2._deck = deck;
				}
				if (deck.isFusionsDeck) _p2._fusionsDeck = deck;
				if (deck.isRemovedDeck) _p2._removedDeck = deck;
			}
		}

		public void SetSlotsContainer(SlotsContainer s)
		{
			if (s.IsInGroup("P1")) _p1._slotsContainer = s;
			if (s.IsInGroup("P2")) _p2._slotsContainer = s;
		}

		public void SetHand(Hand h)
		{
			if(h.IsInGroup("P1")) _p1._hand = h;
			if(h.IsInGroup("P2")) _p2._hand = h;
		}

		public void SetManabar(Manabar mb)
		{
			if(mb.IsInGroup("P1")) _p1._manabar = mb;
			if(mb.IsInGroup("P2")) _p2._manabar = mb;
		}

		public void SetHealthbar(Healthbar hb)
		{
			_healthbar = hb;
		}

		public void SetCommunicationLabel(CommunicationLabel cl)
		{
			_communicationLabel = cl;
		}
#endregion
}
