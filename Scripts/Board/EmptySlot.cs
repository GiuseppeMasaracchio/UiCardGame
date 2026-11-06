using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class EmptySlot : Panel
{
	public Card currentCreature { private set; get; }

	public override void _Ready()
	{
		ChildEnteredTree += (Node n) =>
			currentCreature = n as Card;
		
		ChildExitingTree +=  (Node n) => 
			currentCreature = null;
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
