using Godot;
using System;
using System.Linq;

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

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.IsReleased())
		{
			GameManager.Instance.StartSummoning(this);
		}
	}

	public int GetCreaturesCount()
	{
		int counter = 0;
		foreach (Control s in _slots)
			if (s is Card)
				counter++;
		
		return counter;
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
