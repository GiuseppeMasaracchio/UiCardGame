using Godot;

public partial class AbilitiesRef : Node
{
	public GameTypes.AbilityInfo[] allAbliities =
	[
		new (GameTypes.AbilityID.nothing, 0, "", 0, DoNothig ),
		new (GameTypes.AbilityID.buffAttack, 2, "Buff this\ncard attack", 0, BuffAttack),
		new (GameTypes.AbilityID.buffHealth, 3, "Buff this\ncard health", 0,  BuffHealth),
		new (GameTypes.AbilityID.drawToken, 4, "Draw a token\nfrom its deck", 1, DrawToken),
		new (GameTypes.AbilityID.drawCreature, 5, "Draw a creature\nfrom its deck", 1, DrawCreature),
	];
	private PackedScene iconsScene = GD.Load<PackedScene>("res://Scenes/Card/ability_button.tscn");

	public AbilityButton GetAbilityButton(GameTypes.AbilityID _id)
	{
		AbilityButton temp = iconsScene.Instantiate<AbilityButton>();
		temp.currentAbilityInfo = allAbliities[(int)_id];
		
		return temp;
	}

	private static void DoNothig(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		//Alternativamente non posso salvare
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
		p1.tokensDeck.TakeFirst().TransferTo(p1.hand);
	}

	private static void DrawCreature(Card self, PlayerReferences p1, PlayerReferences p2)
	{
		p1.creaturesDeck.TakeFirst().TransferTo(p1.hand);
	}
}
