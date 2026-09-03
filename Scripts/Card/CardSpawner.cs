using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class CardSpawner : Node
{
	public PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/Card/card.tscn");
	private Card tempCard;
	
	
	public Card GenerateCard(string name, int attack, int health, AbilitiesRef.AbilityID abilityId, string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.SetCreaturesName(name);
		tempCard.body.SetStats(attack, health);
		
		int sacrifices = attack + health - 1 - Mediator.Instance.GetAbilityInfo(abilityId).minSacrifices;
		tempCard.body.SetSacrifices(sacrifices);
		
		if (abilityId != AbilitiesRef.AbilityID.nothing)
		{
			var icon = Mediator.Instance.GetAbilityIcon(abilityId);
			tempCard.body.SetAbility(icon);
		}
		tempCard.AddToGroup(group);
		
		return tempCard;
	}
	
	public void InitTokensDeck(Deck tokensDeck, string group)
	{
		for (int i = 0; i < 21; i++)
		{
			tempCard = GenerateCard("Token", 0, 1, AbilitiesRef.AbilityID.nothing, group);
			tempCard.isToken = true;
			 
			tokensDeck.cardArray.Add(tempCard);
			tempCard.GetAdoptedFrom(tokensDeck);
		}
	}

	public Array<Card> GenerateTutorialsDeck(string group)
	{
		Array<Card> tempDeck = new();
		Card tempCard;
		int i;

		for (int k = 0; k < 1; k++)
		{
			for (i = 0; i < 3; i++)
			{
				tempCard = GenerateCard($"Lvl {i}", i - 1, i, (AbilitiesRef.AbilityID)i + 1, group);
				tempDeck.Add(tempCard);
			}
		}

		return tempDeck;
	}
	
	public void InitTestDeck(Deck testDeck, string group)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int k = 0; k < 3; k++)
			{
				if (i == 0) tempCard = GenerateCard("Lvl " + i, 0, 1, 0, group);
				else tempCard = GenerateCard("Lvl " + i, i, i, AbilitiesRef.AbilityID.buffAttack, group);
				
				testDeck.cardArray.Add(tempCard);
				tempCard.GetAdoptedFrom(testDeck);
			}
		}
		testDeck.cardArray.Shuffle();
	}
}
