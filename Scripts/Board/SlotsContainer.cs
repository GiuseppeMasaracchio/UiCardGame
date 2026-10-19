using Godot;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Array<EmptySlot> slots = new();

	public override void _Ready()
	{
		foreach (Node n in GetChildren())
		{
			slots.Add(n as EmptySlot);
			if(GetParent().IsInGroup("P2"))
				slots.Reverse();
		}
	}

	public void OnCreatureSummon()
	{
		// for (int i = 0; i < slots.Count - 2; i++)
		// {
		// 	if (slots[i].GetChildOrNull<Card>(0) != null
		// 	    && slots[i + 1].GetChildOrNull<Card>(0) == null
		// 	    && slots[i + 2].GetChildOrNull<Card>(0) != null)
		// 		SignalFusion();
		// }
		
	}
	
	public EmptySlot GetRandomEmptySlot()
	{
		var idx = GD.RandRange(0, slots.Count - 1);
		while(slots[idx].GetChildOrNull<Card>(0) != null)
			idx = GD.RandRange(0, slots.Count - 1);
		
		return slots[idx];
	}

	public int GetCreaturesCount()
	{
		Array<Card> temp = new();

		Card c;
		for (int i = 0; i < slots.Count-1; i++)
		{
			c = slots[i].GetChildOrNull<Card>(0);
			if(c != null)
				temp.Add(c);
		}
		return temp.Count;
	}

	public Card GetRandomCreature()
	{
		Array<Card> temp = new();
		
		Card c;
		for (int i = 0; i < slots.Count-1; i++)
		{
			c = slots[i].GetChildOrNull<Card>(0);
			if(c != null)
				temp.Add(c);
		}
		temp.Shuffle();
		return temp[0];
	}

	public Card GetCreatureAt(int index)
	{
		return slots[index].GetChildOrNull<Card>(0);
	}

	public void MoveCreatureTo(Card creature, int idx)
	{
		if (slots[idx].GetChildCount() > 0) return;
		
		creature.GetAdoptedFrom(slots[idx]);
	}
}
