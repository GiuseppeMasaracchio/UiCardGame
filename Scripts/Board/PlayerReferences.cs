using Godot;
using System.Threading.Tasks;

public partial class PlayerReferences : Node
{
	[Export] public Hand hand;
	[Export] public SlotsContainer slotsContainer;
	[Export] public Manabar manabar;

	[ExportGroup("Decks")] 
	[Export] public Deck tokensDeck, removedDeck, fusionsDeck;

	private Deck _cd;
	[Export] public Deck creaturesDeck
	{
		get => _cd;
		set
		{
			if (value == _cd)
				return;
			
			_cd = value;
			ready = true;
		}
	}

	private bool playersFirstTurn = true;
	private BoardReferences _boardRef;

	public bool ready = false;

	#region CPU
	public async Task PlayEasyMode()
	{
		//Pesca random
		if (GD.RandRange(0, 1) == 1) DrawFrom(tokensDeck);
		else DrawFrom(creaturesDeck);

		var currentHand = hand.GetCurrentHand();
		//Evoca tutti quelli che non necessitano sacrifici
		for (int i = currentHand.Count - 1; i >= 0; i--)
		{
			if (currentHand[i].body.GetSacrifices() == 0)
			{
				currentHand[i].ShowBack(false);
				currentHand[i].TransferTo(slotsContainer.GetRandomEmptySlot());
				await Task.Delay(1000);
			}
		}

		//Evoca le carte forti
		for (int i = 0; i < currentHand.Count; i++)
		{
			if (currentHand[i].GetState() != GameTypes.CardStates.inHand) 
				continue;
			if (currentHand[i].body.GetSacrifices() > slotsContainer.GetCreaturesCount())
				continue;

			for (int k = 0; k < currentHand[i].body.GetSacrifices(); k++)
			{
				slotsContainer.GetRandomCreature(-1).TransferTo(removedDeck);
				await Task.Delay(1000);
			}

			//evoca esattamente la prima carta possibile e poi passa
			currentHand[i].ShowBack(false);
			currentHand[i].TransferTo(slotsContainer.GetRandomEmptySlot());
			break;
		}

		await Task.Delay(1000);
	}

	private bool dontSacrifice = false;

	public async Task PlayHardMode(PlayerReferences p1)
	{
		if (p1.slotsContainer.GetCreaturesCount() > 0)
			PlayAgainstCreatures(p1);
		else
			PlayAgainstEmptyBoard();
		
		await Task.Delay(1000);
	}

	private Card ChooseCreatureToSummon(bool dontSacrifice)
	{
		var bigCreatures = hand.GetCreaturesWithSacrifices();
		var expendables = hand.GetExpendables();
		var creaturesOnBoard = slotsContainer.GetCreaturesCount();

		foreach (var c in bigCreatures)
		{
			var condition = dontSacrifice
				? c.body.GetSacrifices() - expendables.Count - creaturesOnBoard
				: c.body.GetSacrifices() - expendables.Count - creaturesOnBoard - 1;
			if (condition == 1)
			{
				DrawFrom(tokensDeck);
				return c;
			}
		}

		return null;
	}

	private void PlayAgainstCreatures(PlayerReferences p1)
	{
		//Osserva la board dell'avversario
		var oppIndex = p1.slotsContainer.GetBestCreatureIndex();
		var oppCreature = p1.slotsContainer.GetElementAtIndex(oppIndex);

		//Osserva se hai il counter sulla board
		if (slotsContainer.GetElementAtIndex(oppIndex) is Card att
		    && att.body.GetAttack() >= ((Card)oppCreature).body.GetHealth())
			dontSacrifice = true;

		//Scegli cosa evocare
		var creatureToSummon = ChooseCreatureToSummon(dontSacrifice);

		//Pesca se non l'hai ancora fatto
		if (creatureToSummon == null)
		{
			DrawFrom(creaturesDeck);
			creatureToSummon = hand.GetCurrentHand()[0];
		}

		//Evoca tutte le carte con 0 sacrifici
		foreach (var c in hand.GetExpendables())
		{
			c.ShowBack(false);
			c.TransferTo(slotsContainer.GetRandomEmptySlot());
		}
		
		if (creatureToSummon.body.GetSacrifices() > slotsContainer.GetCreaturesCount())
			return;

		//Sacrifica per evocare roba grossa
		for (int i = 0; i < creatureToSummon.body.GetSacrifices(); i++)
		{
			var sacrifice = slotsContainer.GetRandomCreature(oppIndex);
			sacrifice.TransferTo(removedDeck);
		}

		//Roba grossa evocata
		creatureToSummon.ShowBack(false);
		creatureToSummon.TransferTo(dontSacrifice ? 
			slotsContainer.GetRandomEmptySlot() 
			: slotsContainer.GetElementAtIndex(oppIndex));

		//Attiva tutte le abilità (in serie) che puoi
		foreach (var c in slotsContainer.GetAllCreatures())
		{
			if (c.body.currentAbility == null
			    || c.body._abilitiesContainer.GetChildCount() == 0) 
				continue;
			
			if (c.body.currentAbility.currentAbilityInfo.manaCost > manabar.currentMana)
				continue;
			
			c.body.currentAbility.currentAbilityInfo.Activate(c, _boardRef._playersRef, _boardRef._opponentsRefs);
			manabar.SpendMana(c.body.currentAbility.currentAbilityInfo.manaCost);
		}
	}

	private void PlayAgainstEmptyBoard()
	{
		//Scegli cosa evocare
		var creatureToSummon = ChooseCreatureToSummon(dontSacrifice);
		
		//Pesca se non l'hai ancora fatto
		if (creatureToSummon == null)
		{
			DrawFrom(creaturesDeck);
			creatureToSummon = hand.GetCurrentHand()[0];
		}

		//Evoca tutte le carte con 0 sacrifici
		foreach (var c in hand.GetExpendables())
		{
			c.ShowBack(false);
			c.TransferTo(slotsContainer.GetRandomEmptySlot());
		}

		if (creatureToSummon.body.GetSacrifices() > slotsContainer.GetCreaturesCount())
			return;
		
		//Sacrifica per evocare roba grossa
		for (int i = 0; i < creatureToSummon.body.GetSacrifices(); i++)
		{
			var sacrifice = slotsContainer.GetRandomCreature(-1);
			sacrifice.TransferTo(removedDeck);
		}
		
		//Roba grossa evocata
		creatureToSummon.ShowBack(false);
		creatureToSummon.TransferTo(slotsContainer.GetRandomEmptySlot());
		
		//Attiva tutte le abilità (in serie) che puoi
		foreach (var c in slotsContainer.GetAllCreatures())
		{
			if (c.body.currentAbility == null
			    || c.body._abilitiesContainer.GetChildCount() == 0) 
				continue;

			if (c.body.currentAbility.currentAbilityInfo.manaCost > manabar.currentMana)
				continue;
			
			c.body.currentAbility.currentAbilityInfo.Activate(c, _boardRef._playersRef, _boardRef._opponentsRefs);
			manabar.SpendMana(c.body.currentAbility.currentAbilityInfo.manaCost);
		}
	}
	#endregion

	public void SetBoardReferences(BoardReferences board)
	{
		_boardRef = board;
	}

	public void DrawStartingHand()
	{
		if (hand == null 
		    || creaturesDeck == null) 
			return;
			
		for(int i = 0; i < 4; i++)
			DrawFrom(creaturesDeck);
	}

	private void DrawFrom(Deck d)
	{
		if (d.cardArray.Count == 0)
		{
			_boardRef._communicationLabel.NewHint("This deck is empty");
			return;
		}
		
		if (d.type == GameTypes.DeckTypes.removed)
			return;

		var cardToDraw = d.TakeFirst();
		
		if (cardToDraw.IsInGroup("P1")) 
			cardToDraw.ShowBack(false);
		
		cardToDraw.TransferTo(hand);
	}

	public void TurnDraw(Deck d)
	{
		if (!d.IsInGroup("P1") || _boardRef.matchSystem.activePlayer != 1)
			return;
		
		if (_boardRef.summonSystem.removedCreaturesQueue.Count != 0 
		    || _boardRef.matchSystem.hasPlayerDrawn) 
			return;
		
		DrawFrom(d);
		
		_boardRef.matchSystem.hasPlayerDrawn = true;
		_boardRef._communicationLabel.NewHint("Select a card");
	}

	public void StartTurn()
	{
		//Partiamo da 0 mana
		if (playersFirstTurn)
		{
			playersFirstTurn = false;
			return;
		}
		
		//if (manabar == null) return;
		
		manabar.IncreaseMaxMana();
		manabar.Refillmana();
	}

	public void ResetDecks()
	{
		creaturesDeck.cardArray.Clear();
		Mediator.Instance.GetTutorialDeck(creaturesDeck);
	}

	public void SetCreaturesDeck(Deck d)
	{
		if (d.cardArray.Count == 0)
			return;

		foreach (var c in d.cardArray)
		{
			c.RemoveFromGroup("P1");
			c.RemoveFromGroup("P2");
			
			c.AddToGroup(creaturesDeck.GetGroups()[0]);
			creaturesDeck.cardArray.Add(c);
			c.TransferTo(creaturesDeck);
		}
		creaturesDeck.startingCards = creaturesDeck.cardArray;
	}

	public void ShowFusions()
	{
		foreach(var c in hand.GetCurrentHand())
			c.SetVisible(false);
		
		foreach(var f in fusionsDeck.cardArray)
			f.TransferTo(hand);
	}

	public void HideFusions()
	{
		foreach(var f in fusionsDeck.cardArray)
			f.TransferTo(fusionsDeck);
		
		foreach(var c in hand.GetCurrentHand())
			c.SetVisible(true);
	}
}
