using Godot;
using System;

public partial class Card : Control
{

	private int boardIndex;
	[Export] private NinePatchRect _highlightFrame;
	[Export] private NinePatchRect _cardBack;

	[ExportGroup("AdditionalScripts")]
	[Export] private CardStats stats;
	[Export] private CardConditions conditions;
	[ExportGroup("Labels")] 
	[ExportSubgroup("Header")] 
	[Export] private Label _nameLabel, _sacrificesLabel;
	[ExportSubgroup("Body")]
	[Export] private Label _attackLabel, _healthLabel;
	
	public bool isToken = false;

	
	
	
	public override void _GuiInput(InputEvent @event)
	{
		if(@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{ 
			GameManager.Instance.OnCardClick(this);
		}
	}
	
	private void UpdateCondition(CardConditions.ConditionsEnum newState)
	{
		conditions.Update(newState);
	
		if (newState is CardConditions.ConditionsEnum.removed 
		    or CardConditions.ConditionsEnum.inDeck)
			MouseFilter = MouseFilterEnum.Ignore;
			
			
		if(newState is CardConditions.ConditionsEnum.inHand 
		   or CardConditions.ConditionsEnum.onBoard)
			MouseFilter = MouseFilterEnum.Stop;
	}
	
	public void UpdateName(string newName)
	{
		Name = newName;
		_nameLabel.Text = newName;
	}

	public void UpdateStats(int attack, int health)
	{
		stats.Update(attack, health);

		_attackLabel.Text = stats.currentStats.X.ToString();
		_healthLabel.Text = stats.currentStats.Y.ToString();
	}

	public void UpdateSacrifices(int sacrifices)
	{
		stats.sacrificesNeeded = sacrifices;
		
		for (int i = 0; i < sacrifices; i++)
			_sacrificesLabel.Text += "/";
	}
	
	public int GetAttack()
	{
		return stats.currentStats.X;
	}

	public int GetHealth()
	{
		return stats.currentStats.Y;
	}

	public int GetSacrifices()
	{
		return stats.sacrificesNeeded;
	}

	public CardConditions.ConditionsEnum GetCurrentCondition()
	{
		return conditions.currentCondition;
	}

	public void ShowBack(bool b)
	{
		_cardBack?.SetVisible(b);
	}

	public void GetAdoptedFrom<T>(T toBeParent)
	{
		switch (toBeParent)
		{
			case Hand:
				UpdateCondition(CardConditions.ConditionsEnum.inHand);
				break;
			
			case EmptySlot e:
				UpdateCondition(CardConditions.ConditionsEnum.onBoard);
				boardIndex = e.GetIndex();
				break;
			
			case Deck d:
				if(d.type == Deck.DeckTypes.removed)
				{
					stats.Reset();
					UpdateStats(stats.currentStats.X,  stats.currentStats.Y);
					UpdateCondition(CardConditions.ConditionsEnum.removed);
					break;
				}
				UpdateCondition(CardConditions.ConditionsEnum.inDeck);
				ShowBack(true);
				break;
		}
		if (toBeParent is not Node temp) return;
		
		if(GetParent() != null) Reparent(temp, false); 
		else temp.AddChild(this);
		SetPosition(Vector2.Zero);
	}
}