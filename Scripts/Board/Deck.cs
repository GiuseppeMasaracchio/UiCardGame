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
	//public Array<Card> cardArray = new();

	// public Deck(DeckTypes _type)
	// {
	// 	type = _type;
	// }
	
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
		return GetChildOrNull<Card>(0);
	}

	// public Card TakeFirst()
	// {
	// 	if (cardArray.Count == 0) return null;
	// 	
	// 	Card temp = cardArray[0];
	// 	cardArray.RemoveAt(0);
	// 	return temp;
	// }
}
