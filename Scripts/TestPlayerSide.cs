using Godot;
using System;

public partial class TestPlayerSide : Control
{
	public Hand _hand;
	public Deck _deck, _tokensDeck, _removedDeck, _fusionsDeck;
	public SlotsContainer _slotsContainer;
	public Manabar _manabar;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void SelectCard(Card c)
	{
		foreach (Node n in _hand.GetChildren())
		{
			if (n.GetIndex() != c?.GetIndex())
				((Control)n).SetVisible(false);
		}
	}

	
	public void AddToHandFromDeck(Deck d)
	{
		if (d.isRemovedDeck) return;
		if (d._deck.Count == 0)
		{
			GD.Print("Non ci sono carte nel mazzo");
			return;
		}

		Card temp = d.TakeFirst();
		temp.SetPosition(Vector2.Zero);
		temp.Reparent(_hand, false);
	}

	public void RemoveCard(Card c)
	{
		if(c.isToken) c.SetVisible(false);
		c.SetPosition(Vector2.Zero);
		c.Reparent(_removedDeck, false);
	}
}
