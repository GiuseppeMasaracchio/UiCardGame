using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class CardSpawner : Node
{
	private PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/Card/card.tscn");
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
			var icon = Mediator.Instance.GetAbilityButton(abilityId);
			tempCard.body.SetAbility(icon);
		}
		
		
		tempCard.AddToGroup(group);
		
		return tempCard;
	}

	public Card GenerateFusionCard(string name, int attack, int health, AbilitiesRef.AbilityID[] abilityId,
		string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		
		
		
		return tempCard;
	}
	
	public void GenerateTokensDeck(Deck d, string group)
	{
		for (int i = 0; i < 10; i++)
		{
			tempCard = GenerateCard("Token", 0, 1, AbilitiesRef.AbilityID.nothing, group);
			tempCard.isToken = true;
			tempCard.GetAdoptedFrom(d);
			//d.cardArray.Add(tempCard);
		}
	}

	public void GenerateTutorialsDeck(Deck d, string group)
	{
		int i;

		for(int k = 0; k < 4; k++)
		for (i = 0; i < 3; i++)
		{
			if(i == 0)
				tempCard = GenerateCard($"Lvl {i}", 0, 1, AbilitiesRef.AbilityID.nothing, group);
			else tempCard = GenerateCard($"Lvl {i}", i, i + 1, (AbilitiesRef.AbilityID)GD.RandRange(1,3), group);
			tempCard.GetAdoptedFrom(d);
			//d.cardArray.Add(tempCard);
		}
	}
}
