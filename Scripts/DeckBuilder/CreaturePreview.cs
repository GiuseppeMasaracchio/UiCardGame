using Godot;
using System;

public partial class CreaturePreview: NinePatchRect
{
	[Export] private Label _label;
	[Export] public Card _creature = new();
	[Export] public Vector2 cardOffset;

	private DeckBuilder _builder;

	public void Initialize(DeckBuilder builder)
	{
		_builder = builder;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb 
		    && mb.ButtonIndex == MouseButton.Left 
		    && mb.Pressed)
		{
			_builder.RemoveEntry(this);
		}
	}

	public override void _Ready()
	{
		MouseEntered += () =>
		{
			GD.Print($"Entry Position: {GetGlobalPosition()}");
			GD.Print($"Entry rect center:  {GetRect().GetCenter()}");
			GD.Print($"Entry global rect center: {GetGlobalRect().GetCenter()}");
			var position = GetGlobalRect().GetCenter() + cardOffset;
			_builder.ShowDeckEntryPreview(_creature, position);
		};
		MouseExited += () => _builder.HideDeckEntryPreview();
	}


	public void SetNewPreview(Card creature)
	{
		_label.Text = creature.GetCreaturesName();
		_creature = creature;
	}	
}
