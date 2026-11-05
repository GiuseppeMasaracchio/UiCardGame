using Godot;
using Godot.Collections;

public partial class FightingSystem (BoardReferences boardRef) : Node
{
	private Node attacker, defender;

	public void P1Attacks()
	{
		for (int i = 0; i < 4; i++)
		{
			attacker = boardRef._p1.slotsContainer.ReturnAtIndex(i);
			defender = boardRef._p2.slotsContainer.ReturnAtIndex(i);
			
			GD.Print(attacker.GetName() + " slot:  " + +attacker.GetParent().GetIndex());
			GD.Print(defender.GetName() + " slot:  " + +defender.GetParent().GetIndex());
			

			if (attacker is not Card a) continue;

			if (defender is not Card d)
			{
				boardRef._healthbar.DamageP2(a.body.GetAttack());
				continue;
			}

			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.TransferTo(boardRef._p2.removedDeck);
			}
			else
				d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}

	public void P2Attacks()
	{
		for (int i = 0; i < 4; i++)
		{
			attacker = boardRef._p2.slotsContainer.ReturnAtIndex(i);
			defender = boardRef._p1.slotsContainer.ReturnAtIndex(i);
			
			if (attacker is not Card a) continue;

			if (defender is not Card d)
			{
				boardRef._healthbar.DamageP1(a.body.GetAttack());
				continue;
			}

			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.TransferTo(boardRef._p1.removedDeck);
			}
			else
				d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}
}
