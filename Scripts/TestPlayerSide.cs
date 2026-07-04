using Godot;
using System;

public partial class TestPlayerSide
{
	public Hand _hand;
	public Deck _deck, _tokensDeck, _removedDeck, _fusionsDeck;
	public SlotsContainer _slotsContainer;
	public Manabar _manabar;
	
	public void PlayTurn()
	{
		//Pesca random
		if(GD.RandRange(0, 1) == 1) _tokensDeck.TakeFirst().GetAdoptedFrom(_hand);
		else _deck.TakeFirst().GetAdoptedFrom(_hand);
		
		var cardsToSummon = _hand.GetOrderedCards();
		
		//Evoca tutte quelle che puoi
		foreach (var card in cardsToSummon)
		{
			if (card.sacrificesNeeded == 0)
			{
				card.ShowBack(false);
				card.GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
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
				}
				card.ShowBack(false);
				card.GetAdoptedFrom(_slotsContainer.GetRandomEmptySlot());
				break;
			}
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
