using Godot;
using System;
using Godot.Collections;

public partial class SlotsContainer : BoxContainer
{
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
			if (n.GetChildCount() > 0) counter++;
		}

		return counter;
	}
}
