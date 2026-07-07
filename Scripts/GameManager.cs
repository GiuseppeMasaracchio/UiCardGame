using Godot;
using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;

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

	private Card _cardToSummon;
	private Dictionary<Card, int> removedQueue = new Dictionary<Card, int>();


	private int activePlayer = 0;
	private bool isFirstTurn = true;
	private bool canAttack = false;
	private bool hasDrawn = false;
	
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;
	private PassButton _passButton;
	private TestPlayerSide _p1 = new TestPlayerSide(), _p2 = new TestPlayerSide();

	private int testIndex = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		
		Input.MouseMode = Input.MouseModeEnum.Confined;
	}

	public override void _PhysicsProcess(double delta)
	{
		//Lo devo mettere qui per evitare roba non ancora inizializzata quando chiamo i metodi
		if (isFirstTurn) 
		{
			StartGame();
			isFirstTurn = false;
		}
	}
	
	public override void _Input(InputEvent @event)
	{
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click")) CancelAction();
	}
	
	public void OnThisCardClick(Card c)
	{
		if (c.IsInGroup("P2")) return;
		
		if (!hasDrawn) return;
		
		switch (c.GetCurrentStatus())
		{
			case CardStates.inHand:
				SelectCreatureToSummon(c);
				break;
			
			case CardStates.onBoard:
				if(_cardToSummon == null) c.ActivateEffects();
				
				if (_cardToSummon != null 
				    && _cardToSummon.sacrificesNeeded > 0) SacrificeCreature(c);
				break;
		}
	}
	
	public void OnSlotClick(EmptySlot s)
	{
		if (s.IsInGroup("P2")) return;
		if (_cardToSummon == null) return; //se non c'è la carta
		if(_cardToSummon.sacrificesNeeded != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
		
		//Carta reparentata allo slot
		s.SummonThisCreature(_cardToSummon);
		
		//Ri-mostra la mano
		_p1._hand.ShowHand(true);
		
		//Liberare le variabili per una nuova evocazione
		_cardToSummon = null;
		removedQueue.Clear();
	}

	public void OnDeckClick(Deck deck)
	{
		if (deck.IsInGroup("P2")) return;
		
		if (hasDrawn) return;
		DrawFromThisDeck(deck);
		_communicationLabel.UpdateText("Seleziona la carta da evocare", true);
		
		hasDrawn = true;
	}
	
#region Summoning Mechanic
	public void SelectCreatureToSummon(Card c)
	{
		//Esci se non ci sono i sacrifici
		if (c.sacrificesNeeded > _p1._slotsContainer.GetCreaturesCount()) 
		{
			_communicationLabel.UpdateText("Mancano le creature\nda sacrificare", true);
			return;
		}

		//Evidenzia la carta che stai evocando
		_p1._hand.ShowOnlyThisCard(c); 

		if (c.sacrificesNeeded - removedQueue.Count == 0) 
			_communicationLabel.UpdateText("Seleziona lo slot per evocare", true);
		else
			_communicationLabel.UpdateText("Sacrifica " + (c.sacrificesNeeded - removedQueue.Count), false);
		
		_cardToSummon = c;
	}

	
	public void SacrificeCreature(Card c)
	{
		//Coda nell'eventualità di cancellare l'evocazione
		removedQueue.Add(c, c.GetParent().GetIndex());
		
		c.GetAdoptedFrom(_p1._removedDeck);
		
		if(_cardToSummon.sacrificesNeeded - removedQueue.Count > 0)
			_communicationLabel.UpdateText("Ancora " + (_cardToSummon.sacrificesNeeded - removedQueue.Count) + " sacrifici", false);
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
		deck.TakeFirst().GetAdoptedFrom(_p1._hand);
	}
	

	public void CancelAction()
	{
		if (_cardToSummon == null) return;
		
		//Ri-aggiunta delle carte sacrificate
		foreach (KeyValuePair<Card, int> kvp in removedQueue)
		{
			if(kvp.Key.isToken) kvp.Key.SetVisible(true);
			kvp.Key.GetAdoptedFrom(_p1._slotsContainer.GetChildren()[kvp.Value]);
		}
		//Ri-mostra la mano
		_p1._hand.ShowHand(true);
		//Libera le variabili
		_cardToSummon = null;
		removedQueue.Clear();
		_communicationLabel.UpdateText("", true);
	}

	public async System.Threading.Tasks.Task GameOver(string winnerName)
	{
		_communicationLabel.UpdateText(winnerName + " ha vinto!", false);
		await Task.Delay(1500);
		GetTree().Quit();
	}
	
#region TurnMechanics
	public async Task StartGame()
	{
		if (_p1 == null || _p2 == null) return;
		_p1.BeginTurn(isFirstTurn);
		_p2.BeginTurn(isFirstTurn);

		if (_passButton == null) return;
		
		activePlayer = GD.RandRange(1, 2);
		if (activePlayer == 1)
		{
			_communicationLabel.UpdateText("Pesca da un mazzo", true);
			_passButton._timer.Start();
		}
		else
		{
			_communicationLabel.UpdateText("Tocca al P2", false);
			await _p2.PlayTurn();
			Battle();
			_communicationLabel.UpdateText("Il P2 ha passato", true);
		}
		
		isFirstTurn = false;
	}
	
	public async void EndTurn()
	{
		//if (activePlayer != 1) return; //Se è il turno dell'avversario 
		if (!hasDrawn) return; //Se non è manco partito il tuo turno
		if (_cardToSummon != null) return; //Se stai evocando qualcosa (evita missclick)

		
		if (canAttack) Battle();
		else canAttack = true;

		if (activePlayer == 1)
		{
			activePlayer = 2;
			_communicationLabel.UpdateText("Tocca al P2", false);
			_p2.BeginTurn(isFirstTurn);
			await _p2.PlayTurn();
			Battle();
			_communicationLabel.UpdateText("Il P2 ha passato", true);
		}

		_communicationLabel.UpdateText("Pesca da un mazzo", true);
		_p1.BeginTurn(isFirstTurn);
		hasDrawn = false;
		activePlayer = 1;
		_passButton.ResetTimer();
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

		public void SetPassButton(PassButton pb)
		{
			_passButton = pb;
		}
#endregion
}
