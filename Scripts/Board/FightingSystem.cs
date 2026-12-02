using Godot;
using Godot.Collections;
using System.Threading.Tasks;

public partial class FightingSystem (BoardReferences boardRef) : Node
{
	private Node attacker, defender;
	private Vector2 startPosition, endPostion;

	public async Task P1Attacks()
	{
		for (int i = 0; i <= 4; i++)
		{
			attacker = boardRef._p1.slotsContainer.GetElementAtIndex(i);
			defender = boardRef._p2.slotsContainer.GetElementAtIndex(i);


			if (attacker is not Card a) 
				continue;
			

			await boardRef._selectionArrow.SetNewPath(a, ((Control)defender), false);
			
			
			if (defender is not Card d)
			{
				boardRef._healthbar.DamageP2(a.body.GetAttack());
				continue;
			}
			
			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.TransferTo(boardRef._p2.removedDeck);
				continue;
			}
			
			d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}

	public async Task P2Attacks()
	{
		for (int i = 0; i <= 4; i++)
		{
			attacker = boardRef._p2.slotsContainer.GetElementAtIndex(i);
			defender = boardRef._p1.slotsContainer.GetElementAtIndex(i);
			
			if (attacker is not Card a) 
				continue;
			
			await boardRef._selectionArrow.SetNewPath(a, ((Control)defender), true);

			if (defender is not Card d)
			{
				boardRef._healthbar.DamageP1(a.body.GetAttack());
				continue;
			}

			int newHp = d.body.GetHealth() - a.body.GetAttack();
			if (newHp <= 0)
			{
				d.TransferTo(boardRef._p1.removedDeck);
				continue;
			}
			
			d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}
}
