using System;
using Godot;

public partial class Card : Control
{
	[Export] private NinePatchRect _cardBack;
	[Export] private Label _nameLabel;

	[ExportGroup("AdditionalScripts")]
	[Export] public CardBody body;

	
	
	private GameTypes.CardStates state;
	
	public bool isToken = false;
	public bool isFusion = false;
	public int lastBoardIndex = -1;

	public override void _GuiInput(InputEvent @event)
	{
		if(@event is InputEventMouseButton mb 
		   && mb.Pressed 
		   && mb.ButtonIndex == MouseButton.Left)
		{
			if (isFusion)
			{
				Mediator.Instance.OnFusionClick(this);
				return;
			}
			Mediator.Instance.OnCardClick(this);
		}
	}
	
	public void SetCreaturesName(string newName)
	{
		Name = newName;
		
		_nameLabel.HorizontalAlignment = (newName.Length > 6) ? 
			HorizontalAlignment.Left 
			: HorizontalAlignment.Center;
		
		_nameLabel.AddThemeFontSizeOverride("font_size", (newName.Length > 6) ? 
			200 
			: 250);
		_nameLabel.Text = newName;
	}

	public string GetCreaturesName()
	{
		return _nameLabel.Text;
	}
	
	private void SetState(GameTypes.CardStates newState)
	{
		state =  newState;
		switch (newState)
		{
			//Mazzi
			case GameTypes.CardStates.removed
				or GameTypes.CardStates.inDeck:
				
				MouseFilter = MouseFilterEnum.Pass;
				body.currentAbility?.SetSelectable(false);
				break;
			
			//Mano
			case GameTypes.CardStates.inHand:
				
				MouseFilter = MouseFilterEnum.Stop;
				break;
			
			//Terra
			case GameTypes.CardStates.onBoard:
				if(_cardBack.IsVisible())
					ShowBack(false);
				
				MouseFilter = MouseFilterEnum.Stop;
				body.currentAbility?.SetSelectable(true);
				break;
		}
	}
	
	public GameTypes.CardStates GetState()
	{
		return state;
	}

	public void ShowBack(bool b)
	{
		_cardBack?.SetVisible(b);
	}
	
	public void TransferTo<T>(T toBeParent)
	{
		if (toBeParent is not Node temp) return;
		
		switch (toBeParent)
		{
			case Hand:
				SetState(GameTypes.CardStates.inHand);
				Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardDrawn);
				break;
			
			case EmptySlot e:
				SetState(GameTypes.CardStates.onBoard);
				lastBoardIndex = e.GetIndex();
				Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardPlayed);
				break;
			
			case Deck d:
				if(d.type == GameTypes.DeckTypes.removed)
				{
					body.Reset();
					body.SetStats(body.currentStats.X,  body.currentStats.Y);
					SetState(GameTypes.CardStates.removed);
					Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardRemoved);
					break;
				}
				SetState(GameTypes.CardStates.inDeck);
				ShowBack(true);
				break;
		}
		
		if(GetParent() != null) 
			Reparent(temp, false); 
		
		else temp.AddChild(this);
		SetPosition(Vector2.Zero);
	}
}