using Godot;
using System;
using System.Threading.Tasks;

public class TestPlayerSide
{
	public Hand _hand;
	public Deck _deck, _tokensDeck, _removedDeck, _fusionsDeck;
	public SlotsContainer _slotsContainer;
	public Manabar _manabar;

	private bool playersFirstTurn = true;
	

	public async Task PlayTurn()
	{
		//Pesca random
		 if(GD.RandRange(0, 1) == 1) _tokensDeck.TakeFirst().GetAdoptedFrom(_hand);
		 else _deck.TakeFirst().GetAdoptedFrom(_hand);
		
		var currentHand = _hand.GetCurrentHand();
		//Evoca tutti quelli che non necessitano sacrifici
		for (int i = currentHand.Count - 1; i >= 0; i--)
		{
			if (currentHand[i].sacrificesNeeded == 0)
			{
				currentHand[i].ShowBack(false);
				currentHand[i].GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
				GD.Print($"Evocazione di {currentHand[i].Name}");
				await Task.Delay(1000);
			}
		}
		//Evoca le carte forti
		for (int i = 0; i < currentHand.Count; i++)
		{
			if (currentHand[i].GetCurrentStatus() != GameManager.CardStates.inHand) continue; 
			if (currentHand[i].sacrificesNeeded > _slotsContainer.GetCreaturesCount()) continue;

			for (int k = 0; k < currentHand[i].sacrificesNeeded; k++)
			{
				_slotsContainer.GetRandomCreature().GetAdoptedFrom(_removedDeck);
				GD.Print($"Sacrificio di {currentHand[i].Name}");
				await Task.Delay(1000);
			}
			
			//evoca esattamente la prima carta possibile e poi passa
			currentHand[i].ShowBack(false);
			currentHand[i].GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
			GD.Print($"Evocazione di {currentHand[i].Name}");
			break;
		}
		await Task.Delay(1000);
	}

	public void DrawStartingHand()
	{
		if (_hand == null || _deck == null) return;
			
		for(int i = 0; i < 4; i++)
			_deck.TakeFirst().GetAdoptedFrom(_hand);
	}
	

		public void BeginTurn()
	{
		//Partiamo da 0 mana
		if (playersFirstTurn)
		{
			playersFirstTurn = false;
			return;
		}
		
		if (_manabar == null) return;
		
		_manabar.AddEmptyMana();
		_manabar.Refillmana();
	}
	
}
