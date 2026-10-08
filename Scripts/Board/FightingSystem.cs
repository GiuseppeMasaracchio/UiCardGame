using Godot;
using Godot.Collections;

public partial class FightingSystem (BoardReferences boardRef) : Node
{
	private Array<Node> attackers, defenders;

	public void P1Attacks()
	{
		attackers = boardRef._p1.slotsContainer.GetSlots();
		defenders =  boardRef._p2.slotsContainer.GetSlots();

		for (int i = 0; i < attackers.Count - 1; i++)
		{
			if (attackers[i] is not Card a) continue;

			if (defenders[i] is not Card d)
			{
				boardRef._healthbar.DamageP2(a.body.GetAttack());
				continue;
			}
			
			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.GetAdoptedFrom(boardRef._p2.removedDeck);
			}
			else
				d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}

	public void P2Attacks()
	{
		attackers = boardRef._p2.slotsContainer.GetSlots();
		defenders = boardRef._p1.slotsContainer.GetSlots();

		for (int i = 0; i < attackers.Count - 1; i++)
		{
			if (attackers[i] is not Card a) continue;

			if (defenders[i] is not Card d)
			{
				boardRef._healthbar.DamageP1(a.body.GetAttack());
				continue;
			}

			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.GetAdoptedFrom(boardRef._p1.removedDeck);
			}
			else
				d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}
}
