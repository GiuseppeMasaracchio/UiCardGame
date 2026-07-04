using Godot;
using System;

public partial class EmptySlot : Panel
{
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			GameManager.Instance.OnSlotClick(this);
		}
	}

	public void SummonThisCreature(Card c)
	{
		c.SetPosition(Vector2.Zero);
		c.Reparent(this, false);
		c.UpdateStatus(GameManager.CardStates.onBoard);
	}
}
