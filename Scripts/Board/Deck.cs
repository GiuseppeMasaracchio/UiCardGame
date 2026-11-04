using Godot;
using Godot.Collections;

public partial class Deck : Control
{
	

	[Export] public MiscInfo.DeckTypes type;
	public Array<Card> cardArray = new ();
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		if (type != MiscInfo.DeckTypes.tokens) return;
		
		GenerateTokensDeck();
		ChildEnteredTree += (Node n) =>
		{
			if(n.GetIndex() > 10) 
				((Control)n).SetVisible(false);
		};
	}
	
	private void GenerateTokensDeck()
	{
		for (int i = 0; i < 10; i++)
		{
			var tempInfo = new MiscInfo.CardInfo("Token", 0, 1, (int)MiscInfo.AbilityID.nothing);
			var tempCard = Mediator.Instance.GenerateCard(tempInfo);
			tempCard.isToken = true;
			tempCard.AddToGroup(GetParent().GetGroups()[0]);
			tempCard.GetAdoptedFrom(this);
			cardArray.Add(tempCard);
		}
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
		if (cardArray.Count == 0) return null;
		
		Card temp = cardArray[0];
		cardArray.RemoveAt(0);
		return temp;
	}
}
