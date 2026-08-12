using Godot;
using System;
using Godot.Collections;

public partial class Deck : Control
{
	public Array<Card> cardArray = new Array<Card>();

	[Export] public bool isDeck, isTokensDeck, isRemovedDeck, isFusionsDeck;
		
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		GameManager.Instance.SetDecks(this);
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left ||
			@event is InputEventScreenTouch st && st.Pressed)
		{
			GameManager.Instance.OnDeckClick(this);
		}
	}

	public Card TakeFirst()
	{
		var temp = cardArray[0];
		cardArray.RemoveAt(0);
		return temp;
	}
}
