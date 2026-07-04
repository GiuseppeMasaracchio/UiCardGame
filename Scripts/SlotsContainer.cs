using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Godot.Collections.Array<Card> currentCreatures = new Godot.Collections.Array<Card>();
	private Godot.Collections.Array<EmptySlot> emptySlots = new Godot.Collections.Array<EmptySlot>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetSlotsContainer(this);
	}

	private void ScanBoard()
	{
		
		foreach(Node n in GetChildren())
			currentCreatures.Add(n.GetChildOrNull<Card>(0));
	}

	public int GetCreaturesCount()
	{
		
		ScanBoard();

		return currentCreatures.Count;
	}

	public Card GetRandomCreature()
	{
		ScanBoard();
		
		currentCreatures.Shuffle();
		return currentCreatures[0];
	}
	

	public EmptySlot GetRandomEmptySlot()
	{
		foreach(Node n in GetChildren())
			if (n is EmptySlot) 
				emptySlots.Add(n as EmptySlot);
		
		emptySlots.Shuffle();

		return emptySlots[0];
	}
}
