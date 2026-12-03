using Godot;
using Godot.Collections;

public partial class Deck : Control
{
	[Export] public GameTypes.DeckTypes type;
	public Array<Card> cardArray = new ();
	public Array<Card> startingCards;
	private int index = 0;
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Ready()
	{
		if(type == GameTypes.DeckTypes.tokens)
			InitTokensDeck();
		
		startingCards = cardArray;
	}
	
	private void InitTokensDeck()
	{
		
		ChildOrderChanged += () =>
		{
			for(int i = 0; i < GetChildren().Count; i++)
				if (i > 10)
					GetChild<Card>(i).SetVisible(false);
		};
		GenerateTokensDeck();
	}
	
	private void GenerateTokensDeck()
	{
		for (int i = 0; i < 10; i++)
		{
			var tempInfo = new GameTypes.CardInfo("Token", 0, 1, (int)GameTypes.AbilityID.nothing);
			var tempCard = Mediator.Instance.GenerateCard(tempInfo);
			tempCard.isToken = true;
			tempCard.AddToGroup(GetParent().GetGroups()[0]);
			tempCard.TransferTo(this);
			cardArray.Add(tempCard);
		}
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb 
		    && mb.Pressed 
		    && mb.ButtonIndex == MouseButton.Left 
		    ||
			@event is InputEventScreenTouch st 
			&& st.Pressed)
		{
			Mediator.Instance.OnDeckClick(this);

			if (type == GameTypes.DeckTypes.fusions)
				Mediator.Instance.OnFusionsDeckClick();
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
