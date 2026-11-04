using Godot;

public partial class Card : Control
{
	[Export] private NinePatchRect _cardBack;
	[Export] private Label _nameLabel;

	[ExportGroup("AdditionalScripts")]
	[Export] public CardBody body;
	
	
	private MiscInfo.CardStates state;
	
	public bool isToken = false;
	public int lastBoardIndex = -1;

	public override void _GuiInput(InputEvent @event)
	{
		if(@event is InputEventMouseButton mb 
		   && mb.Pressed 
		   && mb.ButtonIndex == MouseButton.Left)
		{ 
			Mediator.Instance.OnCardClick(this);
		}
	}
	
	public void SetCreaturesName(string newName)
	{
		Name = newName;
		_nameLabel.Text = newName;
	}
	
	private void SetState(MiscInfo.CardStates newState)
	{
		state =  newState;
		switch (newState)
		{
			case MiscInfo.CardStates.removed
				or MiscInfo.CardStates.inDeck:
				MouseFilter = MouseFilterEnum.Pass;
				body.currentAbility?.SetSelectable(false);
				break;
			
			case MiscInfo.CardStates.inHand:
				MouseFilter = MouseFilterEnum.Stop;
				break;
			
			case MiscInfo.CardStates.onBoard:
				MouseFilter = MouseFilterEnum.Stop;
				body.currentAbility?.SetSelectable(true);
				break;
		}
	}
	
	public MiscInfo.CardStates GetState()
	{
		return state;
	}

	public void ShowBack(bool b)
	{
		_cardBack?.SetVisible(b);
	}
	
	public void GetAdoptedFrom<T>(T toBeParent)
	{
		if (toBeParent is not Node temp) return;
		
		switch (toBeParent)
		{
			case Hand:
				SetState(MiscInfo.CardStates.inHand);
				break;
			
			case EmptySlot e:
				SetState(MiscInfo.CardStates.onBoard);
				break;
			
			case Deck d:
				if(d.type == MiscInfo.DeckTypes.removed)
				{
					body.Reset();
					body.SetStats(body.currentStats.X,  body.currentStats.Y);
					SetState(MiscInfo.CardStates.removed);
					break;
				}
				SetState(MiscInfo.CardStates.inDeck);
				ShowBack(true);
				break;
		}
		
		if(GetParent() != null) Reparent(temp, false); 
		else temp.AddChild(this);
		SetPosition(Vector2.Zero);
	}
}