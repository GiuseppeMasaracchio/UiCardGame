using Godot;
using System;
using System.Threading.Tasks;

public partial class PlayerReferences : Node
{
	[Export] public Hand hand;
	[Export] public SlotsContainer slotsContainer;
	[Export] public Manabar manabar;
	
	[ExportGroup("Decks")] 
	[Export] public Deck creaturesDeck, tokensDeck, removedDeck, fusionsDeck;

	private bool playersFirstTurn = true;
	

	public async Task PlayTurn()
	{
		//Pesca random
		 if(GD.RandRange(0, 1) == 1) DrawFrom(tokensDeck);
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
			if (currentHand[i].GetState() != GameTypes.CardStates.inHand) continue; 
			if (currentHand[i].body.GetSacrifices() > slotsContainer.GetCreaturesCount()) continue;

			for (int k = 0; k < currentHand[i].body.GetSacrifices(); k++)
			{
				slotsContainer.GetRandomCreature().TransferTo(removedDeck);
				await Task.Delay(1000);
			}
			
			//evoca esattamente la prima carta possibile e poi passa
			currentHand[i].ShowBack(false);
			currentHand[i].TransferTo(slotsContainer.GetRandomEmptySlot());
			break;
		}
		await Task.Delay(1000);
	}

	public void DrawStartingHand()
	{
		if (hand == null || creaturesDeck == null) return;
			
		for(int i = 0; i < 4; i++)
			DrawFrom(creaturesDeck);
	}

	public void DrawFrom(Deck d)
	{
		if (d.type == GameTypes.DeckTypes.removed) return;
		
		d.TakeFirst().TransferTo(hand);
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
		foreach (var c in slotsContainer.slots)
		{
			var creature = c.GetChildOrNull<Card>(0);
			if(creature != null)
				creature.TransferTo(creaturesDeck);
		}
		
		foreach(var c in removedDeck.cardArray)
			c.TransferTo(creaturesDeck);
	}
}
