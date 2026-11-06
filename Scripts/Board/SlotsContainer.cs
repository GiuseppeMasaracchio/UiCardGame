using Godot;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	private Array<EmptySlot> slots = new();

	//Aggiungere la freccia
	
	public override void _Ready()
	{
		foreach (Node n in GetChildren())
			slots.Add((EmptySlot)n);
		
		if(GetParent().IsInGroup("P2"))
			slots.Reverse();
	}

	
	public EmptySlot GetRandomEmptySlot()
	{
		var temp = slots;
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
		var temp = slots[idx].GetChildOrNull<Node>(0);

		if (temp is Card c)
			return c;
		
		return slots[idx];
	}

	// public void ChangeCreatureSlot(Card creature, int idx)
	// {
	// 	if (slots[idx].GetChildCount() > 0)
	// 		return;
	// 	
	// 	creature.TransferTo(slots[idx]);
	// }
}
