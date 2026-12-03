using Godot;

public partial class CardSpawner : Node
{
	private PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/Card/card.tscn");
	private Card tempCard;

	public void Debug(Deck d)
	{
		int i;
		for(int k = 0; k < 4; k++)
		for (i = 0; i < 3; i++)
		{
			GameTypes.CardInfo tempInfo = (i == 0)
				? new ($"Lvl {i}", 0, 1, (int)GameTypes.AbilityID.nothing)
				: new ($"Lvl {i}", i, i + 1, GD.RandRange(0, 3));
			
			
			GenerateCard(tempInfo);
			tempCard.AddToGroup("P1");
			tempCard.TransferTo(d);
			d.cardArray.Add(tempCard);
		}
	}
	
	public Card GenerateCard(GameTypes.CardInfo cardToGenerate)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.SetCreaturesName(cardToGenerate.name);
		tempCard.body.SetStats(cardToGenerate.attack, cardToGenerate.health);
		
		int sacrifices = Mediator.Instance.GetAbilityInfo((GameTypes.AbilityID)cardToGenerate.abilityId).minSacrifices;
		sacrifices += cardToGenerate.attack + cardToGenerate.health - 1;
		tempCard.body.SetSacrifices(sacrifices);
		
		if ((GameTypes.AbilityID)cardToGenerate.abilityId != GameTypes.AbilityID.nothing)
		{
			var button = Mediator.Instance.GetAbilityButton((GameTypes.AbilityID)cardToGenerate.abilityId);
			tempCard.body.SetAbility(button);
			button.SetOwner(tempCard);
		}
		
		return tempCard;
	}

	public Card GenerateFusion(string name, int attack, int health, GameTypes.AbilityID[] abilityId,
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
			GameTypes.CardInfo tempInfo = (i == 0)
				? new ($"Lvl {i}", 0, 1, (int)GameTypes.AbilityID.nothing)
				: new ($"Lvl {i}", i, i + 1, GD.RandRange(0, 3));
			
			
			tempCard = GenerateCard(tempInfo);
			tempCard.AddToGroup(d.GetParent().GetGroups()[0]);
			tempCard.TransferTo(d);
			d.cardArray.Add(tempCard);
		}
	}
}
