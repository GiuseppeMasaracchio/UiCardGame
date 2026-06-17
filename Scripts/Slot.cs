using Godot;
using System;

public partial class Slot : Panel
{
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.IsReleased())
		{
			GameManager.Instance.SummonInSlot(this);
		}
	}
}
