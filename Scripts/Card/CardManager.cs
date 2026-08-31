using Godot;

public partial class CardGenerator : Node
{
	public PackedScene _cardScene = GD.Load<PackedScene>("res://Scenes/card.tscn");
	private Card tempCard;
	
	
	public Card GenerateCard(string name, int attack, int health, int sacrifices, CardAbilities.AbilityID ability, string group)
	{
		tempCard = _cardScene.Instantiate<Card>();
		tempCard.SetCreaturesName(name);
		tempCard.body.SetStats(attack, health);
		tempCard.body.SetSacrifices(sacrifices);
		if(ability != CardAbilities.AbilityID.nothing)
			tempCard.body.SetAbility(ability);
		tempCard.AddToGroup(group);
		
		return tempCard;
	}
	
	public void InitTokensDeck(Deck tokensDeck, string group)
	{
		for (int i = 0; i < 21; i++)
		{
			tempCard = GenerateCard("Token", 0, 1, 0, CardAbilities.AbilityID.nothing, group);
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
				if (i == 0) tempCard = GenerateCard("Lvl " + i, 0, 1, i, 0, group);
				else tempCard = GenerateCard("Lvl " + i, i, i, i, CardAbilities.AbilityID.buffAttack, group);
				
				testDeck.cardArray.Add(tempCard);
				tempCard.GetAdoptedFrom(testDeck);
			}
		}
		testDeck.cardArray.Shuffle();
	}
}
