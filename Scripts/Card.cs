using Godot;
using System;

public partial class Card : Control
{
	[Export] private Label _nameLabel, _attackLabel, _healthLabel, _sacrificesLabel;
	[Export] private Panel _cardBack;

	private Vector2 startingStats;
	private Vector2 currentStats;
	private GameManager.CardStates status;
	public int sacrificesNeeded;
	public bool isToken = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startingStats = currentStats;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if(@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{ 
			GameManager.Instance.OnThisCardClick(this);
		}
	}
	
	public void UpdateStatus(GameManager.CardStates newState)
	{
		status = newState;
		switch (newState)
		{
			case  GameManager.CardStates.inDeck:
				MouseFilter = MouseFilterEnum.Ignore;
				break;
			
			case GameManager.CardStates.removed:
				MouseFilter = MouseFilterEnum.Ignore;
				break;
			
			case GameManager.CardStates.inHand:
				MouseFilter = MouseFilterEnum.Stop;
				break;
			
			case GameManager.CardStates.onBoard:
				MouseFilter = MouseFilterEnum.Stop;
				break;
		}
	}
	public void UpdateName(string newName)
	{
		Name = newName;
		_nameLabel.Text = newName;
	}

	public void UpdateStats(int attack, int health)
	{
		currentStats = new Vector2(attack, health);

		_attackLabel.Text = currentStats.X.ToString();
		_healthLabel.Text = currentStats.Y.ToString();
	}

	public void UpdateSacrifices(int sacrifices)
	{
		sacrificesNeeded = sacrifices;
		for (int i = 0; i < sacrifices; i++)
			_sacrificesLabel.Text += "/";
	}

	public int GetAttack()
	{
		return (int)currentStats.X;
	}

	public int GetHealth()
	{
		return (int)currentStats.Y;
	}

	public GameManager.CardStates GetCurrentStatus()
	{
		return status;
	}

	public void ShowBack(bool b)
	{
		_cardBack.SetVisible(b);
	}

	public void GetAdoptedFrom<T>(T toBeParent)
	{
		if (toBeParent is not Node) return;
		
		
		if(toBeParent is Hand) UpdateStatus(GameManager.CardStates.inHand);
		if (toBeParent is EmptySlot) UpdateStatus(GameManager.CardStates.onBoard);
		if(toBeParent is Deck)
		{
			Deck deck =  toBeParent as Deck;
			
			if(!deck.isRemovedDeck)
			{
				UpdateStatus(GameManager.CardStates.inDeck);
				ShowBack(true);
			}
			else
			{
				if(isToken) SetVisible(false);
				UpdateStats((int)startingStats.X,  (int)startingStats.Y);
				UpdateStatus(GameManager.CardStates.removed);
			}
		}
		
		Node temp = toBeParent as Node;
		if(GetParent() != null) Reparent(toBeParent as Node, false); 
		else temp.AddChild(this);
		
		SetPosition(Vector2.Zero);
	}

	//To do effetti
	public void ActivateEffects()
	{
		GD.Print("Effetti mancanti");
		return;
	}
}
