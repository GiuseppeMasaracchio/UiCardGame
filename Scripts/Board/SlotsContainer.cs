using Godot;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Array<Node> slots = new();
	private Array<int> indexes = new();

	
	public override void _Ready()
	{
		slots = GetChildren();
		if (GetParent().IsInGroup("P2"))
			slots.Reverse();
	}

	public void UpddateArray(int idx, Node newObj)
	{
		slots[idx] =  newObj;

		// for (int i = 0; i < array.Count - 1 - 2; i++)
		// {
		// 	if (array[i] is Card
		// 	    && array[i + 1] is EmptySlot
		// 	    && array[i + 2] is Card)
		// 		SignalFusion();
		// }
	}

	public EmptySlot GetRandomEmptySlot()
	{
		indexes.Clear();
		for (int i = 0; i < slots.Count; i++)
		{
			if (slots[i] is EmptySlot)
				indexes.Add(i);
		}
		
		if (indexes.Count == 0)
			return null;
		
		indexes.Shuffle();
		return slots[indexes[0]] as EmptySlot;
	}
	

	public int GetCreaturesCount()
	{
		indexes.Clear();
		for (int i = 0; i < slots.Count; i++)
		{
			if(slots[i] is Card)
				indexes.Add(i);
		}
		return indexes.Count;
	}
	
	public Card GetRandomCreature()
	{
		indexes.Clear();
		
		for (int i = 0; i < slots.Count; i++)
		{
			if(slots[i] is Card)
				indexes.Add(i);
		}
		
		if (indexes.Count == 0)
			return null;
		
		indexes.Shuffle();
		return slots[indexes[0]] as Card;
	}

	public Node ReturnAtIndex(int idx)
	{
		return 
			(slots[idx] is Card) ?  
			slots[idx] as Card 
			: slots[idx] as EmptySlot;
	}

	// public void ChangeCreatureSlot(Card creature, int idx)
	// {
	// 	if (slots[idx].GetChildCount() > 0)
	// 		return;
	// 	
	// 	creature.TransferTo(slots[idx]);
	// }
}
