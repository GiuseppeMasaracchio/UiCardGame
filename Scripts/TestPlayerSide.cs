using Godot;
using System;
using System.Threading.Tasks;

public partial class TestPlayerSide
{
	public Hand _hand;
	public Deck _deck, _tokensDeck, _removedDeck, _fusionsDeck;
	public SlotsContainer _slotsContainer;
	public Manabar _manabar;
	
	public async void PlayTurn()
	{
		//Pesca random
		if(GD.RandRange(0, 1) == 1) _tokensDeck.TakeFirst().GetAdoptedFrom(_hand);
		else _deck.TakeFirst().GetAdoptedFrom(_hand);
		
		var cardsToSummon = _hand.GetCurrentHand();
		
		//Evoca tutte quelle che puoi
		foreach (var card in cardsToSummon)
		{
			if (card.sacrificesNeeded == 0)
			{
				card.ShowBack(false);
				card.GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
				await Task.Delay(60*60*60*60);
			}
		}
		//Sacrifica per evocare roba forte in un posto a caso
		foreach (var card in cardsToSummon)
		{
			if (card.sacrificesNeeded == _slotsContainer.GetCreaturesCount())
			{
				for (int i = 1; i < card.sacrificesNeeded; i++)
				{
					_slotsContainer.GetRandomCreature().GetAdoptedFrom(_removedDeck);
					await Task.Delay(60*60*60*60);
				}
				card.ShowBack(false);
				card.GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
				break;
			}
		}
	}

	public async void PlayTurn2()
	{
		//Pesca random
		if(GD.RandRange(0, 1) == 1) _tokensDeck.TakeFirst().GetAdoptedFrom(_hand);
		else _deck.TakeFirst().GetAdoptedFrom(_hand);
		
		var cardsInHand = _hand.GetCurrentHand();
		
		//Evoca tutte le carte che non necessitano sacrifici
		for (int i = cardsInHand.Count - 1; i > 0; i--)
		{
			if (cardsInHand[i].sacrificesNeeded == 0)
			{
				cardsInHand[i].ShowBack(false);
				cardsInHand[i].GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
				await Task.Delay(60 * 60 * 60 * 60 * 60);
			}
		}
		
		for (int i = 0; i < cardsInHand.Count; i++)
		{
			if (cardsInHand[i].sacrificesNeeded != _slotsContainer.GetCreaturesCount()) continue;

			//Se entra qui ci sono i sacrifici
			for (int k = 0; k < cardsInHand[i].sacrificesNeeded; k++)
			{
				_slotsContainer.GetRandomCreature().GetAdoptedFrom(_removedDeck);//sacrifica n carte
				await Task.Delay(60 * 60 * 60 * 60 * 60);
			}
			//Se arriva qui ha già sacrificato
			cardsInHand[i].GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
		}
	}

		public void BeginTurn(bool isFirst)
	{
		if (isFirst)
		{
			if (_hand == null || _deck == null) return;
			
			for(int i = 0; i < 4; i++) //draw starting hand
				_deck.TakeFirst().GetAdoptedFrom(_hand);
			
			return; //Partiamo da 0 mana
		}

		if (_manabar == null) return;
		_manabar.AddEmptyMana();
		_manabar.Refillmana();
	}
	
}
