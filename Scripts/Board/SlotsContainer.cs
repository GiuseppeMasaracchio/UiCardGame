using Godot;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	[Export] public Array<EmptySlot> slots = new();

	
	public override void _Ready()
	{
		if(IsInGroup("P2"))
			slots.Reverse();
		
		foreach(var s in slots)
			s.AddToGroup(GetGroups()[0]);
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
	
	public Card GetRandomCreature(int exeptionIndex)
	{
		Array<Card> temp = new Array<Card>();
		
		foreach (var s in slots)
			if(s.currentCreature != null 
			   && s.GetIndex() != exeptionIndex) 
				temp.Add(s.currentCreature);
		
		temp.Shuffle();
		return temp[0];
	}

	public int GetBestCreatureIndex()
	{
		System.Collections.Generic.List<Card> temp = new();
		foreach(var s in slots)
			if(s.currentCreature != null)
				temp.Add(s.currentCreature);

		if (temp.Count == 0)
			return -1;
		
		temp.Sort( (a, b) => b.body.GetAttack().CompareTo( a.body.GetAttack() ) );
		
		return temp[0].lastBoardIndex;
	}
	
	public System.Collections.Generic.List<Card> GetAllCreatures()
	{
		System.Collections.Generic.List<Card> temp = new();
		
		foreach (var s in slots)
			if(s.currentCreature != null)
				temp.Add(s.currentCreature);
		
		
		temp.Sort( (a, b) => b.body.GetAttack().CompareTo( a.body.GetAttack() ) );
		return temp;
	}

	public Node GetElementAtIndex(int idx)
	{
		if(slots[idx].GetChildCount() == 0)
			return slots[idx];
		
		return slots[idx].GetChild<Card>(0);
	}

	public void CheckForFusions()
	{
		for (int i = 1; i < 3; i++)
		{
			if (GetElementAtIndex(i - 1) is not Card c1
			    || GetElementAtIndex(i) is not EmptySlot slot
			    || GetElementAtIndex(i + 1) is not Card c2) continue;
			
			
			if(c1.body.GetSacrifices() > 0
			   && c2.body.GetSacrifices() > 0)
				Mediator.Instance.SetSlotForFusion(slot);
		}
	}

	// public void ChangeCreatureSlot(Card creature, int idx)
	// {
	// 	if (slots[idx].GetChildCount() > 0)
	// 		return;
	// 	
	// 	creature.TransferTo(slots[idx]);
	// }
}
