using Godot;

public partial class CardSpawner : Node
{
	private PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/Card/card.tscn");
	private Card tempCard;

	
	public Card GenerateCard(MiscInfo.CardInfo cardToGenerate)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.SetCreaturesName(cardToGenerate.name);
		tempCard.body.SetStats(cardToGenerate.attack, cardToGenerate.health);
		
		int sacrifices = cardToGenerate.attack + cardToGenerate.health - 1 - Mediator.Instance.GetAbilityInfo((MiscInfo.AbilityID)cardToGenerate.abilityId).minSacrifices;
		tempCard.body.SetSacrifices(sacrifices);
		
		if ((MiscInfo.AbilityID)cardToGenerate.abilityId != MiscInfo.AbilityID.nothing)
		{
			var button = Mediator.Instance.GetAbilityButton((MiscInfo.AbilityID)cardToGenerate.abilityId);
			tempCard.body.SetAbility(button);
			button.SetOwner(tempCard);
		}
		
		return tempCard;
	}

	public Card GenerateFusion(string name, int attack, int health, MiscInfo.AbilityID[] abilityId,
		string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		
		
		
		return tempCard;
	}
	

	public void GenerateTutorialsDeck(Deck d)
	{
		int i;
		for(int k = 0; k < 4; k++)
		for (i = 0; i < 3; i++)
		{
			MiscInfo.CardInfo tempInfo = (i == 0)
				? new ($"Lvl {i}", 0, 1, (int)MiscInfo.AbilityID.nothing)
				: new ($"Lvl {i}", i, i + 1, GD.RandRange(0, 3));
			
			
			GenerateCard(tempInfo);
			tempCard.AddToGroup(d.GetParent().GetGroups()[0]);
			tempCard.GetAdoptedFrom(d);
			d.cardArray.Add(tempCard);
		}
	}
}
