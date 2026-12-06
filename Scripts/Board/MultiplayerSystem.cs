using Godot;
using Godot.Collections;

public partial class MultiplayerSystem : Node
{
	private Dictionary<int, Card> cards = new();
	private Dictionary<int, Control> destinations = new();

	private int idx;

	public void SetReferences(PlayerReferences player, PlayerReferences opponent)
	{
		idx = 0;
		
		foreach (var c in player.creaturesDeck.cardArray)
			cards.Add(idx++, c);

		foreach (var c in opponent.creaturesDeck.cardArray)
			cards.Add(idx++, c);
		
		foreach (var c in player.tokensDeck.cardArray)
			cards.Add(idx++, c);
		
		foreach(var c in opponent.tokensDeck.cardArray)
			cards.Add(idx++, c);

		idx = 0;
		
		//Fill with player board
		destinations.Add(idx++, player.tokensDeck);
		destinations.Add(idx++, player.creaturesDeck);
		destinations.Add(idx++, player.removedDeck);
		destinations.Add(idx++, player.fusionsDeck);
		foreach(var s in player.slotsContainer.slots)
			destinations.Add(idx++, s);
		
		//Fill with opponents board
		destinations.Add(idx++, opponent.tokensDeck);
		destinations.Add(idx++, opponent.creaturesDeck);
		destinations.Add(idx++, opponent.removedDeck);
		destinations.Add(idx++, opponent.fusionsDeck);
		foreach(var s in opponent.slotsContainer.slots)
			destinations.Add(idx++, s);
	}

	public int GetIndexFromCard(Card card)
	{
		idx = -1;
		
		foreach(var kvp in cards)
			if (kvp.Value.Equals(card))
				idx = kvp.Key;
		return idx;
	}

	public int GetIndexFromDestination(Control dest)
	{
		idx = -1;
		
		foreach(var kvp in destinations)
			if (kvp.Value.Equals(dest))
				idx = kvp.Key;
		
		return idx;
	}

	public Card GetCardFomIndex(int index)
	{
		Card result = null;
		
		foreach(var kvp in  cards)
			if(kvp.Key.Equals(index))
				result = kvp.Value;
		
		return result;
	}

	public Control GetDestinationFromIndex(int index)
	{
		Control result = null;
		
		foreach(var kvp in destinations)
			if (kvp.Key.Equals(index))
				result = kvp.Value;

		return result;
	}
}
