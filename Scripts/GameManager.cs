using Godot;
using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;

public partial class GameManager : Node2D
{
	public static GameManager Instance;

	private Card _cardToSummon;
	private Dictionary<Card, int> removedQueue = new Dictionary<Card, int>();
	private AbilitiesManager _abilitiesManager = new AbilitiesManager();
	private CardDetailsModal _detailsModal;


	private int ap = 0;
	private int activePlayer
	{
		get => ap;
		set
		{
			if (ap == value) return;
			
			ap = value;
			ManageTurn();
		}
	}
	
	private bool isFirstTurn = true;
	private bool hasGameStarted = false;
	private bool hasP1Drawn = false;

	
	private Healthbar _healthbar;
	private CommunicationLabel _communicationLabel;
	private PassButton _passButton;
	private TestPlayerSide _p1 = new TestPlayerSide(), _p2 = new TestPlayerSide();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		
		//Input.MouseMode = Input.MouseModeEnum.Confined;
	}

	public override async void _PhysicsProcess(double delta)
	{
		if (!hasGameStarted) StartGame();
	}

	
	
	public override void _Input(InputEvent @event)
	{
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click"))
		{
			if(_cardToSummon != null) CancelAction();
			//if (_abilitiesManager.GetCardToActivate() != null) CancelAbilityCasting();
		}	
	}
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			if (c.IsInGroup("P2")) return;
			if(activePlayer != 1) return;
			
			if (!hasP1Drawn) return;
			
			switch (c.GetCurrentStatus())
			{
				case Card.CardStates.inHand:
					SelectCreatureToSummon(c);
					break;
				
				 case Card.CardStates.onBoard:

					if (_cardToSummon == null
					    && _abilitiesManager._cardToActivate == null)
						return;
						
					
					
					if (_cardToSummon != null 
					    && _cardToSummon.sacrificesNeeded > 0) 
						SacrificeCreature(c);
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			if (s.IsInGroup("P2")) return;
			if (activePlayer != 1) return;
			
			if (_cardToSummon == null) return; //se non c'è la carta
			if(_cardToSummon.sacrificesNeeded != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
			
			//Carta reparentata allo slot
			_cardToSummon.GetAdoptedFrom(s);
			
			//Ri-mostra la mano
			_p1._hand.ShowHand(true);
			
			//Liberare le variabili per una nuova evocazione
			_cardToSummon = null;
			removedQueue.Clear();
		}

		public void OnDeckClick(Deck deck)
		{
			if (deck.IsInGroup("P2")) return;
			if (activePlayer != 1) return;
			
			if (hasP1Drawn) return;
			DrawFromThisDeck(deck);
			PrintNewHint("Seleziona la carta\nin mano da evocare");
			PrintNewHint("oppure una carta in campo\nper attivarne l'effetto");
			
			hasP1Drawn = true;
		}

		public void OnPassButtonClick()
		{
			if (activePlayer != 1) return;
			if (!hasP1Drawn) return;
			if (_cardToSummon != null) return;
			
			EndTurn();
		}
		
		public void OnAbilityClick(AbilitiesManager.AbilitiesNames ability)
		{
			if (_abilitiesManager._cardToActivate == null) return;
			
			_abilitiesManager.CastAbility(ability);
		}

		public void OnAbilityHover(AbilitiesManager.AbilitiesNames ability)
		{
			if(_abilitiesManager.detailsModal.IsVisible()) return;
			if(_abilitiesManager._cardToActivate == null) return;
			
			_abilitiesManager.SetHoveredAbility(ability);
		}
	#endregion
	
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

			c.GetAdoptedFrom(c.isToken ? _p1._tokensDeck : _p1._removedDeck);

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
			PrintNewHint("Non ci sono carte nel mazzo");
			//_communicationLabel.UpdateText("Non ci sono carte nel mazzo", true);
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
			if(kvp.Key.isToken) kvp.Key.ShowBack(false);
			kvp.Key.GetAdoptedFrom(_p1._slotsContainer.GetChildren()[kvp.Value]);
		}
		//Ri-mostra la mano
		_p1._hand.ShowHand(true);
		//Libera le variabili
		_cardToSummon = null;
		removedQueue.Clear();
		_communicationLabel.UpdateText("", true);
	}

	public void CancelAbilityCasting()
	{
		_abilitiesManager._cardToActivate = null;
		//_detailsToShow = null;
	}

	public async Task GameOver(string winnerName)
	{
		activePlayer = 0;
		
		_communicationLabel.UpdateText(winnerName + " ha vinto!", false);
		await Task.Delay(1500);
		GetTree().Quit();
	}

	public TestPlayerSide GetPlayerRef(int i)
	{
		if (i == 1) return _p1;
		return _p2;
	}
	
	private List<string> hintList = new List<string>();

	public void PrintNewHint(string newHint)
	{
		if(newHint != null) hintList.Add(newHint);
		if (hintList.Count <= 0) return;
		
		_communicationLabel.UpdateText(hintList[0], true);
		hintList.RemoveAt(0);
	}
	
	#region TurnMechanics

		public void StartGame()
		{
			hasGameStarted = true;
			
			if (_p1 == null || _p2 == null) return;
			_p1.DrawStartingHand();
			_p2.DrawStartingHand();
			
			if (_passButton == null) return;
			if (_communicationLabel == null) return;

			activePlayer = GD.RandRange(1, 2);
		}

		private async void ManageTurn()
		{
			switch (activePlayer)
			{
				case 1:
					if (hasP1Drawn) hasP1Drawn = false;
					PrintNewHint("Pesca da un mazzo");
					//_communicationLabel.UpdateText("Pesca da un mazzo", true);
					_p1.BeginTurn();
					_passButton.ResetTimer();
					break;
				
				case 2:
					_communicationLabel.UpdateText("Tocca al P2", false);
					_p2.BeginTurn();
					await _p2.PlayTurn();
					EndTurn();
					PrintNewHint("Il P2 ha passato");
					//_communicationLabel.UpdateText("Il P2 ha passato", true);
					break;
			}
		}

		public async void EndTurn()
		{
			if (isFirstTurn) isFirstTurn = false;
			else Battle();
			
			activePlayer = (activePlayer == 1) ? 2 : 1;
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

		public void SetCardDetailsModal(CardDetailsModal cdm)
		{
			_detailsModal = cdm;
		}
	#endregion
}
