using Godot;
using System;

public partial class EmptySlot : Panel
{
	public override void _Ready()
	{
		ChildEnteredTree += (Node n) => ((SlotsContainer)GetParent()).UpdateSlots(GetIndex(), n as Card);
		
		ChildExitingTree += (Node n) => ((SlotsContainer)GetParent()).UpdateSlots(GetIndex(), this);
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb 
		    && mb.ButtonIndex == MouseButton.Left 
		    && mb.Pressed)
		{
			Mediator.Instance.OnSlotClick(this);
		}
	}
}
