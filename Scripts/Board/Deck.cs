using Godot;
using System;
using Godot.Collections;

public partial class Deck : Control
{
	 public enum DeckTypes
	 {
	 	creatures,
	 	tokens,
	 	removed,
	 	fusions
	 };

	[Export] public DeckTypes type;
	public Array<Card> cardArray = new();

		
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		if (type != DeckTypes.tokens) return;
		ChildEnteredTree += (Node n) =>
		{
			if(n.GetIndex() > 10) ((Control)n).SetVisible(false);
		};
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left ||
			@event is InputEventScreenTouch st && st.Pressed)
		{
			Mediator.Instance.OnDeckClick(this);
		}
	}

	public Card TakeFirst()
	{
		var temp = cardArray[0];
		cardArray.RemoveAt(0);
		return temp;
	}

	public Deck GetTutorialDeck(string group)
	{
		for (int i = 0; i < 4; i++)
		{
			Mediator.Instance.OnCardGenerated($"Lvl {i}", i, i+1, (CardAbilities.AbilityID)GD.RandRange(0, 4), group);
			
		}
		return this;
	}
}
