using Godot;
using System;

public partial class CardAbilities : Node
{
	public enum AbilitiesEnum
	{
		buffAttack,
		buffHealth,
		drawToken,
		drawCard,
	}

	public string[] descriptions =
	[
		"Buff this card attack",
		"Buff this card health",
		"Draw from the tokens deck",
		"Draw from the creatures deck",
	];

	public int[] manaCosts = 
		[
			2,
			3,
			3,
			4,
		];
	
	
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

	private void BuffAttack(Card self, PlayerManager p1, PlayerManager p2)
	{
		self.UpdateStats(self.GetAttack() + 1, self.GetHealth());
	}

	private void BuffHealth(Card self, PlayerManager p1, PlayerManager p2)
	{
		self.UpdateStats(self.GetAttack(),self.GetHealth() + 1);
	}

	private void DrawToken(Card self, PlayerManager p1, PlayerManager p2)
	{
		p1.tokensDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}

	private void DrawCard(Card self, PlayerManager p1, PlayerManager p2)
	{
		p1.creaturesDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}
}
