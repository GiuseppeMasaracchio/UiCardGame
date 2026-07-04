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
		
	}

	public void BeginTurn(bool isFirst)
	{
		if (isFirst)
		{
			if (_hand == null || _deck == null) return;
			
			for(int i = 0; i < 4; i++) //draw starting hand
				AddToHandFromDeck(_deck);
			
			return; //Partiamo da 0 mana
		}

		if (_manabar == null) return;
		_manabar.AddEmptyMana();
		_manabar.Refillmana();
	}
	
	public void AddToHandFromDeck(Deck d)
	{
		if (d.isRemovedDeck) return;
		if (d.cardArray.Count == 0)
		{
			GD.Print("Non ci sono carte nel mazzo");
			return;
		}

		d.TakeFirst().GetAdoptedFrom(_hand);
	}
}
