using Godot;
using Godot.Collections;

public partial class MultiplayerSystem : Node
{
	private Dictionary<int, Card> cards = new();
	private Dictionary<int, Control> destinations = new();

	private int idx;

	public void SetReferences(PlayerReferences player, PlayerReferences opponent, bool isServer)
	{
		var bottomHalf = isServer ? opponent : player;
		var topHalf = isServer ? player : opponent;
		
		idx = 0;
		
		foreach (var c in bottomHalf.creaturesDeck.cardArray)
			cards.Add(idx++, c);

		foreach (var c in topHalf.creaturesDeck.cardArray)
			cards.Add(idx++, c);
		
		foreach (var c in bottomHalf.tokensDeck.cardArray)
			cards.Add(idx++, c);
		
		foreach(var c in topHalf.tokensDeck.cardArray)
			cards.Add(idx++, c);

		idx = 0;
		
		//Fill with bottom half board
		destinations.Add(idx++, bottomHalf.hand);
		destinations.Add(idx++, bottomHalf.tokensDeck);
		destinations.Add(idx++, bottomHalf.creaturesDeck);
		destinations.Add(idx++, bottomHalf.removedDeck);
		destinations.Add(idx++, bottomHalf.fusionsDeck);
		foreach(var s in bottomHalf.slotsContainer.slots)
			destinations.Add(idx++, s);
		
		//Fill with top half board
		destinations.Add(idx++, topHalf.hand);
		destinations.Add(idx++, topHalf.tokensDeck);
		destinations.Add(idx++, topHalf.creaturesDeck);
		destinations.Add(idx++, topHalf.removedDeck);
		destinations.Add(idx++, topHalf.fusionsDeck);
		foreach(var s in topHalf.slotsContainer.slots)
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
	
	private void ActivePlayerChangeVsGuest()
	{
		// if (activePlayer == 1)
		// {
		// 	boardRef._playersRef.StartTurn();
		// 	boardRef._communicationLabel.NewHint("Host's turn");
		// 	Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
		// 	boardRef._passButton.Reset();
		// 	return;
		// }
		//
		// boardRef._opponentsRefs.StartTurn();
		// boardRef._communicationLabel.NewHint("Guest's turn");
		// Mediator.Instance.StartHighlighting(boardRef._playersRef.creaturesDeck);
		// boardRef._passButton.Reset();
	}
}
