using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Array<Node> slots = new();
	private Array<int> indexes = new();

	public override void _Ready()
	{
		slots = GetChildren();
	}

	public void UpdateSlots<T>(int idx, T node)
	{
		if(node is EmptySlot e)
			slots[idx] = e;
		
		if(node is Card c)
			slots[idx] = c;
	}
	public EmptySlot GetRandomEmptySlot()
	{
		indexes.Clear();
		
		foreach (Node n in slots)
		{
			if(n is  EmptySlot)
				indexes.Add(n.GetIndex());
		}
		
		indexes.Shuffle();
		return slots[indexes[0]] as EmptySlot;
	}

	public int GetCreaturesCount()
	{
		indexes.Clear();
		
		for (int i = 0; i < slots.Count - 1; i++)
		{
			if(slots[i] is Card)
				indexes.Add(i);
		}

		return indexes.Count;
	}

	public Card GetRandomCreature()
	{
		indexes.Clear();

		for (int i = 0; i < slots.Count - 1; i++)
		{
			if(slots[i] is Card)
				indexes.Add(i);
		}
		
		indexes.Shuffle();
		return slots[indexes[0]] as Card;
	}

	public Array<Node> GetSlots()
	{
		var result = slots;
		if(GetParent().IsInGroup("P2"))
			result.Reverse();

		return result;
	}

	public Card GetCardAtIndex(int index)
	{
		Card result;
	
		if (GetParent().IsInGroup("P2"))
			result = slots[slots.Count - 1 - index].GetChildOrNull<Card>(0);
		else
			result = slots[index].GetChildOrNull<Card>(0);
	
		return result;
	}
}
