using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Array<Card> currentCreatures = new Array<Card>();
	private Array<EmptySlot> emptySlots = new Array<EmptySlot>();
	private Array<Node> slots;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		slots = GetChildren();
	}

	private void ScanBoard()
	{
		currentCreatures.Clear();
		
		for (int i = slots.Count - 1; i >= 0; i--)
		{
			if (slots[i].GetChildOrNull<Card>(0) is Card c)
			{
				currentCreatures.Add(c);
			}
		}
	}

	public Array<Card> GetCurrentCreatures()
	{
		ScanBoard();
		return currentCreatures;
	}

	public int GetCreaturesCount()
	{
		
		ScanBoard();
		if (currentCreatures == null) return -1;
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
		emptySlots.Clear();
		
		for (int i = slots.Count - 1; i >= 0; i--)
		{
			if (slots[i] is EmptySlot slot) emptySlots.Add(slot);
		}
		
		if (emptySlots.Count == 0) return null; 
		emptySlots.Shuffle();
		var temp = emptySlots[0];
		emptySlots.RemoveAt(0);
		return temp;
	}

	public Card GetCardAtIndex(int index)
	{
		Card result;
		
		if(GetParent().IsInGroup("P2"))
			result = slots[slots.Count - 1 - index].GetChildOrNull<Card>(0);
		else 
			result = slots[index].GetChildOrNull<Card>(0);
		
		return result;
	}
}
