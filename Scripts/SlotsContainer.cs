using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
	[Export] public Control[] _slots;
	
	private Godot.Collections.Array<int> stats = new Godot.Collections.Array<int>();
	private int stat;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitSlotsContainer(this);
	}
	
	public int GetCreaturesCount()
	{
		int counter = 0;
		foreach (Node n in GetChildren())
		{
			if (n is Card)
				counter++;
		}
		
		return counter;
	}

	public void SwapSlotWithCard(int index, Card c)
	{
		_slots[index].SetVisible(false);
		c.SetPosition(Vector2.Zero);
		c.Reparent(this, false);
		MoveChild(c, index);
	}

	public void SwapCardWithSlot(int index)
	{
		_slots[index].SetVisible(true);
	}
	
	public Godot.Collections.Array<Panel> GetSlots()
	{
		Godot.Collections.Array<Panel> temp = new Array<Panel>();
		foreach(Panel s in _slots)
			temp.Add(s);
		return temp;
	}

	public Godot.Collections.Array<int> GetAttacks()
	{
		foreach (Control s in _slots)
		{
			stat = (s is Card) ? (int)((Card)s).GetStats().X : 0;
			stats.Add(stat);
		}

		return stats;
	}

	public Godot.Collections.Array<int> GetHealthPoints()
	{
		foreach (Control s in _slots)
		{
			stat = (s is Card) ? (int)((Card)s).GetStats().Y : 0;
			stats.Add(stat);
		}
		return stats;
	}
}
