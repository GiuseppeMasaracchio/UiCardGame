using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class GameManager : Node2D
{
	public static GameManager Instance;

	private Card _cardToSummon;
	private Dictionary<Card, int> removedQueue = new Dictionary<Card, int>(); 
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

	
	// private Healthbar _healthbar;
	// private CommunicationLabel _communicationLabel;
	// private PassButton _passButton;
	
	private PlayerManager _p1, _p2;
	private BoardUiManager _boardUiManager;

	[Signal] public delegate void ActivateAbilityEventHandler(Card self, PlayerManager p1,  PlayerManager p2);
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		
		_p1 = GetNode<PlayerManager>("Player1Manager");
		_p2 = GetNode<PlayerManager>("Player2Manager");
		
		_boardUiManager = GetNode<BoardUiManager>("BoardUiManager");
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

					if (_cardToSummon == null)
						
						//ActivateAbility						
					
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
			_p1.hand.ShowHand(true);
			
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
	#endregion
	
	#region Summoning Mechanic
		public void SelectCreatureToSummon(Card c)
		{
			//Esci se non ci sono i sacrifici
			if (c.GetSacrifices() > _p1.slotsContainer.GetCreaturesCount()) 
			{
				_boardUiManager.communicationLabel.AddNewLine("Mancano le creature\nda sacrificare");
				return;
			}

			//Evidenzia la carta che stai evocando
			_p1.hand.ShowOnlyThisCard(c); 

			if (c.GetSacrifices() - removedQueue.Count == 0) 
				PrintNewHint("Seleziona lo slot per evocare");
			else
				_boardUiManager.communicationLabel.WriteText("Sacrifica " + (c.GetSacrifices() - removedQueue.Count));
			
			_cardToSummon = c;
		}
		
		public void SacrificeCreature(Card c)
		{
			//Coda nell'eventualità di cancellare l'evocazione
			removedQueue.Add(c, c.GetParent().GetIndex());

			c.GetAdoptedFrom(c.isToken ? _p1.tokensDeck : _p1.removedDeck);

			if(_cardToSummon.GetSacrifices() - removedQueue.Count > 0)
				_boardUiManager.communicationLabel.WriteText("Ancora " + (_cardToSummon.GetSacrifices() - removedQueue.Count) + " sacrifici");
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
		deck.TakeFirst().GetAdoptedFrom(_p1.hand);
	}

	public void CancelAction()
	{
		if (_cardToSummon == null) return;
		
		//Ri-aggiunta delle carte sacrificate
		foreach (KeyValuePair<Card, int> kvp in removedQueue)
		{
			if(kvp.Key.isToken) kvp.Key.ShowBack(false);
			kvp.Key.GetAdoptedFrom(_p1.slotsContainer.GetChildren()[kvp.Value]);
		}
		//Ri-mostra la mano
		_p1.hand.ShowHand(true);
		//Libera le variabili
		_cardToSummon = null;
		removedQueue.Clear();
		_boardUiManager.communicationLabel.AddNewLine("");
	}
	
	public async Task GameOver(string winnerName)
	{
		activePlayer = 0;
		
		_boardUiManager.communicationLabel.WriteText(winnerName + " ha vinto!");
		await Task.Delay(1500);
		GetTree().Quit();
	}
	
	private List<string> hintList = new List<string>();
	public void PrintNewHint(string newHint)
	{
		if(newHint != null) hintList.Add(newHint);
		if (hintList.Count <= 0) return;
		
		_boardUiManager.communicationLabel.AddNewLine(hintList[0]);
		hintList.RemoveAt(0);
	}
	
	#region TurnMechanics

		public void StartGame()
		{
			hasGameStarted = true;
			
			_p1.DrawStartingHand();
			_p2.DrawStartingHand();
			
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
					_boardUiManager.passButton.ResetTimer();
					break;
				
				case 2:
					_boardUiManager.communicationLabel.WriteText("Tocca al P2");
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
			
			attackerSlots = (activePlayer == 1) ? _p1.slotsContainer.GetChildren() : _p2.slotsContainer.GetChildren();
			defenderSlots = (activePlayer == 1) ? _p2.slotsContainer.GetChildren() : _p1.slotsContainer.GetChildren();

			for (int i = 0; i < 5; i++)
			{
				attacker = attackerSlots[i].GetChildOrNull<Card>(0);
				defender = defenderSlots[^(i+1)].GetChildOrNull<Card>(0); //Ordine inverso perché la board è specchiata

				if (attacker == null) continue;
				
				if(defender == null)
				{
					_boardUiManager.healthbar.AttackPlayer(playerToAttack, attacker.GetAttack());
					continue;
				}

				if (defender.GetHealth() - attacker.GetAttack() <= 0)
				{
					if(defender.IsInGroup("P1")) defender.GetAdoptedFrom(_p1.removedDeck);
					if(defender.IsInGroup("P2")) defender.GetAdoptedFrom(_p2.removedDeck);
					continue;
				}
				
				defender.UpdateStats(defender.GetAttack(), defender.GetHealth() - attacker.GetAttack() );
			}
		}
	#endregion
}
