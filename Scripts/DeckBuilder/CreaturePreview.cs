using Godot;
using System;

public partial class CreaturePreview(DeckBuilder builder): NinePatchRect
{
	[Export] private Label _label;
	[Export] public Card _creature;
	[Export] public Vector2 cardOffset;


	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb 
		    && mb.ButtonIndex == MouseButton.Left 
		    && mb.Pressed)
		{
			builder.RemoveEntry(this);
		}
	}

	public override void _Ready()
	{
		MouseEntered += ShowPreviewCard;
		MouseExited += () => _creature.Hide();
	}

	private void ShowPreviewCard()
	{
		var targetPosition = GetGlobalRect().GetCenter();
		targetPosition += cardOffset; 
		_creature.SetGlobalPosition(targetPosition);
		_creature.Show();
	}
	public void SetNewPreview(Card creature)
	{
		_label.Text = creature.GetName();
		_creature = creature;
	}	
}
