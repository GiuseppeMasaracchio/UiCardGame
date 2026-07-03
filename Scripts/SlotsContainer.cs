using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Godot.Collections.Array<Card> currentCards;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitSlotsContainer(this);
	}

	// public int GetCreaturesCount()
	// {
	// 	int counter = 0;
	// 	foreach (Node n in GetChildren())
	// 	{
	// 		if (n.GetChildCount() > 0) counter++;
	// 	}
	//
	// 	return counter;
	// }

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
