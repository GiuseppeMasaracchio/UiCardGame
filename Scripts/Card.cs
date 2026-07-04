using Godot;
using System;

public partial class Card : Control
{
	[Export] private Label _nameLabel, _attackLabel, _healthLabel;
	[Export] private Panel _cardBack;

	private Vector2 stats;
	private GameManager.CardStates status;
	public int sacrificesNeeded;
	public bool isToken = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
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
		stats = new Vector2(attack, health);

		_attackLabel.Text = stats.X.ToString();
		_healthLabel.Text = stats.Y.ToString();
	}

	public int GetAttack()
	{
		return (int)stats.X;
	}

	public int GetHealth()
	{
		return (int)stats.Y;
	}

	public GameManager.CardStates GetCurrentStatus()
	{
		return status;
	}

	public void ShowBack(bool b)
	{
		_cardBack.SetVisible(b);
	}

	public void GetAdoptedFrom<T>(T whatever)
	{
		if (whatever is not Node) return;
		Node temp = whatever as Node;
		
		SetPosition(Vector2.Zero);
		if(GetParent() != null) Reparent(whatever as Node, false); 
		else temp.AddChild(this);
	}

	//To do effetti
	public void ActivateEffects()
	{
		GD.Print("Effetti mancanti");
		return;
	}
}
