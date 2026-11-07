using Godot;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	[Export] private Array<EmptySlot> slots = new();

	//Aggiungere la freccia
	
	public override void _Ready()
	{
		
		if(GetParent().IsInGroup("P2"))
			slots.Reverse();
	}

	
	public EmptySlot GetRandomEmptySlot()
	{
		var temp = slots.Duplicate();
		for (int i = 0; i < temp.Count; i++)
		{
			if(temp[i].currentCreature != null)
				temp.RemoveAt(i);
		}
		temp.Shuffle();
		return temp[0];
	}
	

	public int GetCreaturesCount()
	{
		int count = 0;		
		
		foreach(var slot in slots)
			if(slot.currentCreature != null)
				count++;
		
		return count;
	}
	
	public Card GetRandomCreature()
	{
		Array<Card> temp = new Array<Card>();
		
		foreach (var s in slots)
			if(s.currentCreature != null)
				temp.Add(s.currentCreature);
		
		temp.Shuffle();
		return temp[0];
	}

	public Node ReturnAtIndex(int idx)
	{
		if(slots[idx].GetChildCount() == 0)
			return slots[idx];
		
		var temp = slots[idx].GetChildOrNull<Card>(0);
		return temp;
	}

	// public void ChangeCreatureSlot(Card creature, int idx)
	// {
	// 	if (slots[idx].GetChildCount() > 0)
	// 		return;
	// 	
	// 	creature.TransferTo(slots[idx]);
	// }
}
