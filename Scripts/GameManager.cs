using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class GameManager : Node2D
{
	public static GameManager Instance;

	private Card _cardToSummon;
	private Dictionary<Card, int> removedQueue = new Dictionary<Card, int>();
	private AbilitiesManager _abilitiesManager = new AbilitiesManager();
	private CardManager _cardManager = new CardManager();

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
	
	private PlayerManager _p1 = new PlayerManager(), _p2 = new PlayerManager();
	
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
		//Provvisorio
		if(Input.IsActionJustPressed("Esc")) GetTree().Quit();
		if(Input.IsActionJustPressed("Right Click"))
		{
			if(_cardToSummon != null) CancelAction();
			if (_abilitiesManager.detailsModal.IsVisible()) _abilitiesManager.HideDetailsModal();
		}	
	}
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			if (c.IsInGroup("P2")) return;
			if(activePlayer != 1) return;
			
			if (!hasP1Drawn) return;
			
			switch (c.GetCurrentCondition())
			{
				case CardConditions.ConditionsEnum.inHand:
					SelectCreatureToSummon(c);
					break;
				
				 case CardConditions.ConditionsEnum.onBoard:

					if (_cardToSummon == null
					    && _abilitiesManager._cardToActivate == null)
						
						_abilitiesManager.ShowDetailsModal(c);
					
					if (_cardToSummon != null 
					    && removedQueue.Count < _cardToSummon.GetSacrifices()) 
						
						SacrificeCreature(c);
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			if (s.IsInGroup("P2")) return;
			if (activePlayer != 1) return;
			
			if (_cardToSummon == null) return; //se non c'è la carta
			if(_cardToSummon.GetSacrifices() != removedQueue.Count) return; //se non si sono sacrificate abbastanza carte
			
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
			if (_abilitiesManager == null) return;
			
			if (activePlayer != 1) return;
			if (_abilitiesManager._cardToActivate == null) return;
			
			_abilitiesManager.CastAbility(ability);
		}

		public void OnAbilityHover(AbilitiesManager.AbilitiesNames ability)
		{
			if (_abilitiesManager == null || _abilitiesManager.detailsModal == null) return;
			
			if (activePlayer != 1) return;
			if(_abilitiesManager.detailsModal.IsVisible()) return;
			if(_abilitiesManager._cardToActivate == null) return;
			
			_abilitiesManager.SetHoveredAbility(ability);
		}
	#endregion
	
	#region Summoning Mechanic
		public void SelectCreatureToSummon(Card c)
		{
			//Esci se non ci sono i sacrifici
			if (c.GetSacrifices() > _p1._slotsContainer.GetCreaturesCount()) 
			{
				_communicationLabel.AddNewLine("Mancano le creature\nda sacrificare");
				return;
			}

			//Evidenzia la carta che stai evocando
			_p1._hand.ShowOnlyThisCard(c); 

			if (c.GetSacrifices() - removedQueue.Count == 0) 
				PrintNewHint("Seleziona lo slot per evocare");
			else
				_communicationLabel.WriteText("Sacrifica " + (c.GetSacrifices() - removedQueue.Count));
			
			_cardToSummon = c;
		}
		
		public void SacrificeCreature(Card c)
		{
			//Coda nell'eventualità di cancellare l'evocazione
			removedQueue.Add(c, c.GetParent().GetIndex());

			c.GetAdoptedFrom(c.isToken ? _p1._tokensDeck : _p1._removedDeck);

			if(_cardToSummon.GetSacrifices() - removedQueue.Count > 0)
				_communicationLabel.WriteText("Ancora " + (_cardToSummon.GetSacrifices() - removedQueue.Count) + " sacrifici");
			else 
				PrintNewHint("Seleziona lo slot"); 
		}
	#endregion
	public void DrawFromThisDeck(Deck deck)
	{
		if (deck.type == Deck.DeckTypes.removed) return;
		
		if (deck.cardArray.Count <= 0)
		{
			PrintNewHint("Non ci sono carte nel mazzo");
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
		_communicationLabel.AddNewLine("");
	}
	
	public async Task GameOver(string winnerName)
	{
		activePlayer = 0;
		
		_communicationLabel.WriteText(winnerName + " ha vinto!");
		await Task.Delay(1500);
		GetTree().Quit();
	}

	public PlayerManager GetPlayerRef(int i)
	{
		if (i == 1) return _p1;
		return _p2;
	}
	
	private List<string> hintList = new List<string>();
	public void PrintNewHint(string newHint)
	{
		if(newHint != null) hintList.Add(newHint);
		if (hintList.Count <= 0) return;
		
		_communicationLabel.AddNewLine(hintList[0]);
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
					_p1.BeginTurn();
					_passButton.ResetTimer();
					break;
				
				case 2:
					_communicationLabel.WriteText("Tocca al P2");
					_p2.BeginTurn();
					await _p2.PlayTurn();
					EndTurn();
					PrintNewHint("Il P2 ha passato");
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
				switch (deck.type)
				{
					case Deck.DeckTypes.tokens:
						_cardManager.InitTokensDeck(deck, "P1");
						_p1._tokensDeck = deck;
						break;
					case Deck.DeckTypes.creatures:
						_cardManager.InitTestDeck(deck, "P1");
						_p1._deck =  deck;
						break;
					case Deck.DeckTypes.removed:
						_p1._removedDeck = deck;
						break;
					case Deck.DeckTypes.fusions:
						_p1._fusionsDeck = deck;
						break;
				}
			}

			if (deck.IsInGroup("P2"))
			{
				switch (deck.type)
				{
					case Deck.DeckTypes.tokens:
						_cardManager.InitTokensDeck(deck, "P2");
						_p2._tokensDeck = deck;
						break;
					case Deck.DeckTypes.creatures:
						_cardManager.InitTestDeck(deck, "P2");
						_p2._deck = deck;
						break;
					case Deck.DeckTypes.removed:
						_p2._removedDeck = deck;
						break;
					case Deck.DeckTypes.fusions:
						_p2._fusionsDeck = deck;
						break;
				}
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
			_abilitiesManager.detailsModal = cdm;
		}
	#endregion
}
