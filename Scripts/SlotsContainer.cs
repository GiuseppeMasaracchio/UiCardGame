using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Godot.Collections.Array<Card> currentCards = new Godot.Collections.Array<Card>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetSlotsContainer(this);
	}

	private void ScanBoard()
	{
		
		foreach(Node n in GetChildren())
			currentCards.Add(n.GetChildOrNull<Card>(0));
	}

	public int GetCreaturesCount2()
	{
		
		ScanBoard();

		return currentCards.Count;
	}

	public Card GetRandomCreature()
	{
		ScanBoard();
		
		currentCards.Shuffle();
		return currentCards[0];
	}
	

	public EmptySlot GetFirstEmptySlot()
	{
		foreach(Node n in GetChildren())
			if (n is EmptySlot)
				return (EmptySlot)n;

		return null;
	}
}
