using Godot;
using System;

public partial class CardManager : Node
{
	public PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/card_2.tscn");
	private Card tempCard;
	
	
	public Card GenerateCard(string name, int attack, int health, int sacrifices, string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.UpdateName(name);
		tempCard.UpdateStats(attack, health);
		tempCard.UpdateSacrifices(sacrifices);
		tempCard.AddToGroup(group);
		
		return tempCard;
	}
	
	public void InitTokensDeck(Deck tokensDeck, string group)
	{
		for (int i = 0; i < 21; i++)
		{
			tempCard = GenerateCard("Token", 0, 1, 0, group);
			tempCard.isToken = true;
			 
			tokensDeck.cardArray.Add(tempCard);
			tempCard.GetAdoptedFrom(tokensDeck);
		}
	}
	
	public void InitTestDeck(Deck testDeck, string group)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int k = 0; k < 3; k++)
			{
				if (i == 0) tempCard = GenerateCard("Lvl " + i, 0, 1, i, group);
				else tempCard = GenerateCard("Lvl " + i, i, i, i, group);
				
				testDeck.cardArray.Add(tempCard);
				tempCard.GetAdoptedFrom(this);
			}
		}
		testDeck.cardArray.Shuffle();
	}
}
