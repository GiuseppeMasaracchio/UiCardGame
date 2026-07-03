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
	private bool isStartingTurn = true;
	private bool hasDrawn = false;
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;

	// private Manabar _p1Manabar, _p2Manabar;
	// private Deck _p1Deck, _p1FusionsDeck, _p1RemovedDeck;
	// private Deck _p2TokensDeck, _p2Deck, _p2FusionsDeck, _p2RemovedDeck;
	// private Hand _p1Hand, _p2Hand;
	// private SlotsContainer _p1Slots, _p2Slots;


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
			
			testCard?.SetPosition(Vector2.Zero);
			testCard?.ShowBack(false);
			testCard?.Reparent(_p2Slots.GetChildren()[testIndex], false);
			
			testIndex++;
		}

		if (Input.IsPhysicalKeyPressed(Key.S))
		{
			_p2Deck.TakeFirst().Reparent(_p2Hand);
		}
		
	}

	// private void P2Turn()
	// {
	// 	if(_p2Hand == null) return;
	// 	if (_p2TokensDeck == null) return;
	// 	if (_p2Slots == null) return;
	// 	if (_p2Deck == null) return;
	// 	if (_p2Manabar == null) return;
	// 	if (_p2Slots == null) return;
	// 	
	// 	Card cardToSummon = _p2Hand.GetStrongestCard();
	//
	// 	if (cardToSummon == null) return;
	// 	
	// 	if (cardToSummon.sacrificesNeeded - _p2Slots.GetCreaturesCount() > 1) 
	// 		cardToSummon = _p2Hand.GetAnotherCard(cardToSummon);
	//
	// 	//Se manca un solo sacrificio prendi ed evoca un token
	// 	if(cardToSummon.sacrificesNeeded - _p2Slots.GetCreaturesCount() == 1)
	// 	{
	// 		Card temp = _p2TokensDeck.TakeFirst();
	// 		temp.Reparent(_p2Hand);
	// 		
	// 		temp.Reparent(_p2Slots.GetFirstEmptySlot());
	// 	}
	// 	
	// 	//Sacrifica carte
	// 	for(int i = 0; i < cardToSummon.sacrificesNeeded; i++)
	// 	{
	// 		RemoveCard(_p2Slots.GetRandomCreature());
	// 	}
	//
	// 	cardToSummon.Reparent(_p2Slots.GetFirstEmptySlot());
	// }

	public void OnThisCardClick(Card c)
	{
		//if(c.IsInGroup("P1")) _p1.OnCardClick(c);
		//if(c.IsInGroup("P2")) _p2.OnCardClick(c);
	}

	// public void OnThisCardClick(Card c)
 //    {
 //        if (!hasDrawn) return;
 //        
 //        switch (c.GetCurrentStatus())
 //        {
 //        	case CardStates.inHand:
 //        		SummonThisCard(c);
 //        		break;
 //        	
 //        	case CardStates.onBoard:
 //        		if(_selectedCard == null) c.ActivateEffects();
 //        		
 //        		if (_selectedCard != null 
 //        		    && _selectedCard.sacrificesNeeded > 0) SacrificeThisCreature(c);
 //        		break;
 //        }
 //    }
	
#region Summoning Mechanic
	// public void SummonThisCard(Card c)
	// {
	// 	//Controllo esistenza dei sacrifici necessari P1
	// 	if (c.IsInGroup("P1"))
	// 	{
	// 		if (c.sacrificesNeeded > _p1Slots.GetCreaturesCount())
	// 		{
	// 			_communicationLabel.UpdateText("Mancano le creature\nda sacrificare", true);
	// 			return;
	// 		}
	//
	// 		_p1Hand.CardSelected(c);
	// 	}
	//
	// 	//Controllo esistenza dei sacrifici necessari P2
	// 	if (c.IsInGroup("P2"))
	// 	{
	// 		if (c.sacrificesNeeded > _p2Slots.GetCreaturesCount())
	// 		{
	// 			GD.Print("Mancano le creature da sacrificare", true);
	// 			return;
	// 		}
	//
	// 		_p2Hand.CardSelected(c);
	// 	}
	//
	// 	_selectedCard = c;
	// 	if (_selectedCard.sacrificesNeeded - removedQueue.Count == 0) 
	// 		_communicationLabel.UpdateText("Seleziona lo slot per evocare", true);
	// 	else
	// 		_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count) + " sacrifici", false);
	// }

	// public void TrySummonInThisSlot(EmptySlot s)
	// {
	// 	if (_selectedCard == null) return; //se non c'è la carta
	// 	if(_selectedCard.sacrificesNeeded != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
	// 	if (s.GetParent().GetGroups()[0] != _selectedCard.GetGroups()[0]) return; //Se la carta o lo slot non sono suoi
	// 	
	// 	//Carta reparentata allo slot
	// 	_selectedCard.SetPosition(Vector2.Zero);
	// 	_selectedCard.Reparent(s, false);
	// 	_selectedCard.UpdateStatus(CardStates.onBoard);
	// 	
	// 	//Ri-mostra la mano
	// 	if(_selectedCard.IsInGroup("P1")) _p1Hand.ShowHand(true);
	// 	if(_selectedCard.IsInGroup("P2")) _p2Hand.ShowHand(true);
	// 	
	// 	//Liberare le variabili per una nuova evocazione
	// 	_selectedCard = null;
	// 	removedQueue.Clear();
	// }
	
	// public void SacrificeThisCreature(Card c)
	// {
	// 	removedQueue.Add(c, c.GetParent().GetIndex());	//coda nell'eventualità di cancellare l'evocazione
	// 	RemoveCard(c);
	// 	
	// 	if(_selectedCard.sacrificesNeeded - removedQueue.Count > 0)
	// 		_communicationLabel.UpdateText("Ancora " + (_selectedCard.sacrificesNeeded - removedQueue.Count) + " sacrifici", false);
	// 	else _communicationLabel.UpdateText("Seleziona lo slot", true);
	// }
#endregion
	// public void RemoveCard(Card c)
	// {
	// 	if(c.isToken) c.SetVisible(false); //non spunta nel cimitero
	// 	if(c.IsInGroup("P1")) _p1RemovedDeck.AddToDeck(c);
	// 	if(c.IsInGroup("P2")) _p2RemovedDeck.AddToDeck(c);
	// }

	
	public void OnDeckClick(Deck deck)
	{
		if (activePlayer == 2) return;
		
		if (hasDrawn) return;
		
		//DrawFromThisDeck(deck);
		//TO DO: _p1.DrawFromDeck(deck);
		
		_communicationLabel.UpdateText("Seleziona la carta da evocare", true);
		
		hasDrawn = true;
	}
	
	// public void DrawFromThisDeck(Deck deck)
	// {
	// 	if (deck._deck.Count <= 0) return;
	// 	if (removedQueue.Count > 0) return;
	// 	if (deck.isRemovedDeck) return;
	//
	// 	_selectedCard = deck.TakeFirst();
	// 	
	// 	if(deck.IsInGroup("P1")) _p1Hand.AddThisCard(_selectedCard);
	// 	if(deck.IsInGroup("P2")) _p2Hand.AddThisCard(_selectedCard);
	//
	// 	_selectedCard = null;
	// }
	//

	private void CancelAction()
	{
		if (activePlayer != 1) return;
		
		//_p1.StopSummoning();
	}

	// public void CancelAction()
	// {
	// 	if (_selectedCard == null) return;
	// 	
	// 	//Ri-aggiunta delle carte sacrificate
	// 	foreach (KeyValuePair<Card, int> kvp in removedQueue)
	// 	{
	// 		if(kvp.Key.isToken) kvp.Key.SetVisible(true);
	// 		if(kvp.Key.IsInGroup("P1")) kvp.Key.Reparent(_p1Slots.GetChildren()[kvp.Value], false);
	// 		if (kvp.Key.IsInGroup("P2")) kvp.Key.Reparent(_p2Slots.GetChildren()[kvp.Value], false);
	// 	}
	//
	// 	//Ri-mostra la mano
	// 	if (_selectedCard.IsInGroup("P1")) _p1Hand.ShowHand(true);
	// 	if (_selectedCard.IsInGroup("P2")) _p2Hand.ShowHand(true);
	// 	
	// 	_selectedCard = null;
	// 	removedQueue.Clear();
	// 	_communicationLabel.UpdateText("", true);
	// }
	//
#region TurnMechanics
	public void StartGame()
	{
		activePlayer = GD.RandRange(1, 2);

		_communicationLabel.UpdateText((activePlayer == 1) ? "Pesca da un mazzo" : "Tocca al Player 2", false);
		
		//_p2.PlayTurn();
		//P2Turn();
		ChangeActivePlayer();
	}
	
	public void EndTurn()
	{
		if (_selectedCard != null || !hasDrawn) return;

		if(!isStartingTurn)	Battle2();

		ChangeActivePlayer();
	}

	private void ChangeActivePlayer()
	{
		activePlayer = (activePlayer == 1) ? 2 : 1;
		if (isStartingTurn) isStartingTurn = false;

		// if(activePlayer == 1) _p1Manabar.AddMana();
		// else _p2Manabar.AddMana();

		//if(activePlayer == 1) {
		//_p1._manabar.AddMana();
		//_p1._manabar.RefillMana();
		//else{
		//_p2._manabar.AddMana();
		//_p2._manabar.RefillMana;
		//}

		_communicationLabel?.UpdateText("Pesca da un mazzo", false);
		hasDrawn = false;
	}
	
	// public void Battle()
	// {
	// 	int playerToAttack =  (activePlayer == 1) ? 2 : 1;
	// 	Godot.Collections.Array<Node> attackerSlots = null, defenderSlots = null;
	// 	Card attacker = null, defender = null;
	// 	
	// 	attackerSlots = (activePlayer == 1) ? _p1Slots.GetChildren() : _p2Slots.GetChildren();
	// 	defenderSlots = (activePlayer == 1) ? _p2Slots.GetChildren() : _p1Slots.GetChildren();
	//
	// 	for (int i = 0; i < 5; i++)
	// 	{
	// 		attacker = attackerSlots[i].GetChildOrNull<Card>(0);
	// 		defender = defenderSlots[^(i+1)].GetChildOrNull<Card>(0); //Ordine inverso perché la board è specchiata
	//
	// 		if (attacker == null) continue;
	// 		
	// 		if(defender == null)
	// 		{
	// 			_healthbar.AttackPlayer(playerToAttack, attacker.GetAttack());
	// 			continue;
	// 		}
	//
	// 		if (defender.GetHealth() - attacker.GetAttack() <= 0)
	// 		{
	// 			RemoveCard(defender);
	// 			continue;
	// 		}
	// 		
	// 		defender.UpdateStats(defender.GetAttack(), defender.GetHealth() - attacker.GetAttack() );
	// 	}
	// }

	private void Battle2()
	{
		int playerToAttack = (activePlayer == 1) ? 2 : 1;
		Godot.Collections.Array<Node> attackerSlots = null, defenderSlots = null;
		Card attacker = null, defender = null;

		//attackerSlots = (activePlayer == 1) ? _p1._slotsContainer.GetChildren() : _p2._slotsContainer.GetChildren();
		//defenderSlots = (activePlayer == 1) ? _p2._slotsContainer.GetChildren() : _p1._slotsContainer.GetChildren();

		for (int i = 0; i < 5; i++)
		{
			attacker = attackerSlots[i].GetChildOrNull<Card>(0);
			defender = defenderSlots[^(i + 1)].GetChildOrNull<Card>(0); //Ordine inverso perché la board è specchiata

			if (attacker == null) continue;

			if (defender == null)
			{
				_healthbar.AttackPlayer(playerToAttack, attacker.GetAttack());
				continue;
			}

			if (defender.GetHealth() - attacker.GetAttack() <= 0)
			{
				//if(defender.IsInGroup("P1")) _p1.RemoveCard(defender);
				//if(defender.IsInGroup("P2")) _p2.RemoveCard(defender);
				
				//RemoveCard(defender);
				continue;
			}

			defender.UpdateStats(defender.GetAttack(), defender.GetHealth() - attacker.GetAttack());
		}
	}

	#endregion

	public void PrintLabel(string newText, bool fadeout)
	{
		_communicationLabel.UpdateText(newText, fadeout);
	}

 #region InitMethods
// 		public void InitDecks(Deck deck)
// 		{
// 			if (deck.IsInGroup("P1"))
// 			{
// 				if (deck.isDeck)
// 				{
// 					_p1Deck = deck;
// 					_p1Deck.InitTestDeck();
// 				}
// 				if(deck.isFusionsDeck) _p1FusionsDeck = deck;
// 				if (deck.isRemovedDeck) _p1RemovedDeck = deck;
// 			}
//
// 			if (deck.IsInGroup("P2"))
// 			{
// 				if(deck.isTokensDeck) _p2TokensDeck = deck;
// 				if (deck.isDeck)
// 				{
// 					_p2Deck = deck;
// 					_p2Deck.InitTestDeck();
// 				}
// 				if (deck.isFusionsDeck) _p2FusionsDeck = deck;
// 				if (deck.isRemovedDeck) _p2RemovedDeck = deck;
// 			}
// 		}
//
// 		public void InitSlotsContainer(SlotsContainer s)
// 		{
// 			if (s.IsInGroup("P1")) _p1Slots = s;
// 			if (s.IsInGroup("P2")) _p2Slots = s;
// 		}
//
// 		public void InitHand(Hand h)
// 		{
// 			if(h.IsInGroup("P1"))
// 			{
// 				_p1Hand = h;
// 				for (int i = 0; i <= 3; i++)
// 					DrawFromThisDeck(_p1Deck);
// 			}
// 			if(h.IsInGroup("P2"))
// 			{
// 				_p2Hand = h;
// 				for (int i = 0; i <= 3; i++)
// 					DrawFromThisDeck(_p2Deck);
// 			}
// 		}
//
// 		public void InitManabar(Manabar mb)
// 		{
// 			if(mb.IsInGroup("P1")) _p1Manabar = mb;
// 			if(mb.IsInGroup("P2")) _p2Manabar = mb;
// 		}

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
