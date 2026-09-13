using Godot;
using System;

public partial class AbilitiesRef : Node
{
	public enum AbilityID
	{
		nothing,
		buffAttack,
		buffHealth,
		drawToken,
		drawCreature,
	}
	
	public struct AbilityInfo(AbilityID _id, int _manaCost, string _description, int _minSacrifices, Action<Card,  PlayerReferences, PlayerReferences> _activate)
	{
		public AbilityID id = _id;
		public int manaCost = _manaCost;
		public string descritpion = _description;
		public int minSacrifices = _minSacrifices;
		public Action<Card, PlayerReferences, PlayerReferences> Activate = _activate;
	}
	

	public AbilityInfo[] allAbliities =
	[
		new AbilityInfo(AbilityID.buffAttack, 2, "Buff this\ncard attack", 0, BuffAttack),
		new AbilityInfo(AbilityID.buffHealth, 3, "Buff this\ncard health", 0,  BuffHealth),
		new AbilityInfo(AbilityID.drawCreature, 5, "Draw a creature\nfrom its deck", 1, DrawCreature),
		new AbilityInfo(AbilityID.drawToken, 4, "Draw a token\nfrom its deck", 1, DrawToken),
	];
	private PackedScene iconsScene = GD.Load<PackedScene>("res://Scenes/Card/ability_button.tscn");

	public AbilityButton GetAbilityButton(AbilityID _id)
	{
		AbilityButton temp = iconsScene.Instantiate<AbilityButton>();
		temp.currentAbilityInfo = allAbliities[(int)_id];
		
		return temp;
	}
	private static void BuffAttack(Card self, PlayerReferences p1, PlayerReferences p2) 
	{
		self.body.SetStats(self.body.GetAttack() + 1, self.body.GetHealth());
	}

	private static void BuffHealth(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		self.body.SetStats(self.body.GetAttack(),self.body.GetHealth() + 1);
	}

	private static void DrawToken(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		p1.tokensDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}

	private static void DrawCreature(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		p1.creaturesDeck.TakeFirst().GetAdoptedFrom(p1.hand);
	}
}
