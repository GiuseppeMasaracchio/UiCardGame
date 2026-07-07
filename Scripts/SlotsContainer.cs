using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Godot.Collections.Array<Card> currentCreatures = new Godot.Collections.Array<Card>();
	private Godot.Collections.Array<EmptySlot> emptySlots = new Godot.Collections.Array<EmptySlot>();
	private Godot.Collections.Array<Node> slots;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetSlotsContainer(this);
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
		var temp = currentCreatures[0];
		currentCreatures.RemoveAt(0);
		return temp;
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
}
