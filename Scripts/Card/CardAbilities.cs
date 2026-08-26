using Godot;
using System;
using System.Collections.Generic;

public partial class CardAbilities : Node
{
	public enum AbilityID
	{
		buffAttack,
		buffHealth,
		drawToken,
		drawCard,
	}
	
	public struct AbilityInfo(int manaCost, string descritpion)
	{
		public int mana = manaCost;
		public string desc = descritpion;
	}

	public Dictionary<AbilityID, AbilityInfo> allAbilities = new()
	{
		{AbilityID.buffAttack, new AbilityInfo(2,"Buff this card attack")},
		{ AbilityID.buffHealth , new AbilityInfo(3, "Buff this card health")},
		{ AbilityID.drawCard,  new AbilityInfo(4, "Draw a creature from its deck")},
		{AbilityID.drawToken, new AbilityInfo(5, "Draw a token from its deck")},
	};
	
	private PackedScene iconsScene = GD.Load<PackedScene>("res://Scenes/Card/abilities_icons.tscn");

	[Export] private Control _abilitiesContainer;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// private void UpdateAbility(AbilitiesEnum newAbility)
	// {
	// 	AbilitiesIcons tempIcons = iconsScene.Instantiate<AbilitiesIcons>();
	// 	switch (newAbility)
	// 	{
	// 		case AbilitiesEnum.buffAttack:
	// 			tempIcons.currentAbility = newAbility;
	// 			GameManager.Instance.ActivateAbility += BuffAttack;
	// 			break;
	// 		case AbilitiesEnum.buffHealth:
	// 			tempIcons.currentAbility = newAbility;
	// 			GameManager.Instance.SingleTargetAbilities += 
	// 			
	// 			break;
	// 	}
	// 	_abilitiesContainer.AddChild(tempIcons);
	// }

	private void BuffAttack(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		self.body.SetStats(self.body.GetAttack() + 1, self.body.GetHealth());
	}

	private void BuffHealth(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		self.body.SetStats(self.body.GetAttack(),self.body.GetHealth() + 1);
	}

	private void DrawToken(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		p1.tokensDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}

	private void DrawCard(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		p1.creaturesDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}
}
