using Godot;
using System;

public partial class Hand : HBoxContainer
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitHand(this);
	}

	public void CardSelected(Card c)
	{
		foreach (Node n in GetChildren())
		{
			if (n.GetIndex() != c.GetIndex())
				((Control)n).SetVisible(false);
		}
	}


	public void ShowHand(bool b)
	{
		foreach (Node n in GetChildren())
			((Control)n).SetVisible(b);
	}

	public void AddThisCard(Card c)
	{
		c.SetPosition(Vector2.Zero);
		c.UpdateStatus(GameManager.CardStates.inHand);
		c.Reparent(this, false);
		if(IsInGroup("P1")) c.ShowBack(false);
	}

}
