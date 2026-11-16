using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class Hand : HBoxContainer
{
	Godot.Collections.Array<Card> currentHand = new Godot.Collections.Array<Card>();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ChildEnteredTree += (Node n) =>
		{
			if (n.IsInGroup("P1")) ((Card)n).ShowBack(false);
			currentHand.Add(n as Card);
			
			//Modifica del margine tra le carte
			if (currentHand.Count > 4) 
				AddThemeConstantOverride("separation", 50/(currentHand.Count - 2)); 
		};

		ChildExitingTree += (Node n) =>
		{
			currentHand.Remove(n as Card);
			
			//Modifica del margine tra le carte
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
		return currentHand;
	}

	public List<Card> GetCreaturesWithSacrifices()
	{
		var cardList = currentHand.ToList();
		
		foreach(var c in GetExpendables())
			cardList.Remove(c);
		
		cardList.Sort((a, b) => b.body.GetSacrifices().CompareTo(a.body.GetSacrifices()));
		
		return cardList;
	}

	public Godot.Collections.Array<Card> GetExpendables()
	{
		Godot.Collections.Array<Card> temp = new Godot.Collections.Array<Card>();
		foreach (Node n in GetChildren())
		{
			if(n is Card c && c.body.GetSacrifices() == 0)
				temp.Add(c);
		}

		return temp;
	}

	public void ShowHand(bool b)
	{
		foreach (Node n in GetChildren())
			((Control)n).SetVisible(b);
	}
}
