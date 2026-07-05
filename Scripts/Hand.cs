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
	
	public void ShowOnlyThisCard(Card c)
	{
		foreach (Node n in GetChildren())
		{
			if (n.GetIndex() != c.GetIndex())
				((Control)n).SetVisible(false);
		}
	}

	public Godot.Collections.Array<Card> GetCurrentHand()
	{
		//return currentHand; tornare il riferimento causa errore quando questo è modificato
		return new Godot.Collections.Array<Card>(currentHand);
	}

	public void ShowHand(bool b)
	{
		foreach (Node n in GetChildren())
			((Control)n).SetVisible(b);
	}
}
