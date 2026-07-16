using Godot;
using System;

public partial class Healthbar : Control
{
	[Export] private HBoxContainer _p1Hp, _p2Hp;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetHealthbar(this);
	}
	
	public void AttackPlayer(int playerToAttack, int dmg)
	{
		Godot.Collections.Array<Node> bars = (playerToAttack == 1) ? _p1Hp.GetChildren() : _p2Hp.GetChildren();
		int barsNumber = bars.Count - 1;
		Node newParent = null;

		for (int i = 0; i < Mathf.Min(dmg, barsNumber); i++)
		{
			if(playerToAttack == 1)
			{
				((Panel)bars[i]).Modulate = Colors.Red;
				newParent = _p2Hp;
			}
			if(playerToAttack == 2)
			{
				((Panel)bars[i]).Modulate = Colors.Blue;
				newParent = _p1Hp;
			}
			bars[i].Reparent(newParent);
		}
		if(barsNumber - dmg <= 0) GameManager.Instance.GameOver((playerToAttack == 1) ? "P2" : "P1");
	}
}
