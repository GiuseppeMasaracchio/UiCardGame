using Godot;
using System;

public partial class Hand : HBoxContainer
{
	Godot.Collections.Array<Card> currentHand = new Godot.Collections.Array<Card>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetHand(this);

		ChildEnteredTree += (Node n) =>
		{
			if (n.IsInGroup("P1")) ((Card)n).ShowBack(false);
			currentHand.Add(n as Card);
			if (currentHand.Count > 4) 
				AddThemeConstantOverride("separation", 50/(currentHand.Count - 2)); 
		};

		ChildExitingTree += (Node n) =>
		{
			currentHand.Remove(n as Card);
			if(currentHand.Count < 4) AddThemeConstantOverride("separation", 50);
			else AddThemeConstantOverride("separation", 50/currentHand.Count); 
		};
	}
	

	private void ScanHand()
	{
		foreach(Node c in GetChildren())
			currentHand?.Add(c as Card);
	}

	public Card GetStrongestCard()
	{
		ScanHand();
		
		Card temp = currentHand[0];
		for(int i = 1; i < currentHand.Count; i++)
			if(currentHand[i]?.GetAttack() > temp?.GetAttack())
				temp = currentHand[i];
		
		return temp;
	}

	public Card GetAnotherCard(Card toRemove)
	{
		currentHand.Remove(toRemove);
		
		Card temp = currentHand[0];
		for(int i = 1; i < currentHand.Count; i++)
			if(currentHand[i].GetAttack() > temp.GetAttack())
				temp = currentHand[i];
		
		return temp;
	}

	public void HighlightCard(Card c)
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
	
	

	// public void AddThisCard(Card c)
	// {
	// 	c.SetPosition(Vector2.Zero);
	// 	c.UpdateStatus(GameManager.CardStates.inHand);
	// 	c.Reparent(this, false);
	// 	if(IsInGroup("P1")) c.ShowBack(false);
	// }

}
