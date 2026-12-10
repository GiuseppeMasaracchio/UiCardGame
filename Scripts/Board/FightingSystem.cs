using Godot;
using System.Threading.Tasks;

public partial class FightingSystem (BoardReferences boardRef) : Node
{
	private Node attacker, defender;
	private Vector2 arrowStartPosition, arrowEndPostion;

	public async Task Fight(int activePlayerID)
	{
		if (activePlayerID == 1)
		{
		    await P1Attacks();
		    return;
		}
		
		await P2Attacks();
	}
	private async Task P1Attacks()
	{
		for (int i = 0; i <= 4; i++)
		{
			attacker = boardRef._playersRef.slotsContainer.GetElementAtIndex(i);
			defender = boardRef._opponentsRefs.slotsContainer.GetElementAtIndex(i);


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
				if(!boardRef.isMultiplayer)
					d.TransferTo(boardRef._opponentsRefs.removedDeck);
				else
					boardRef.SyncronizeTransferTo(d, boardRef._opponentsRefs.removedDeck);
				
				continue;
			}
			
			d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}

	private async Task P2Attacks()
	{
		for (int i = 0; i <= 4; i++)
		{
			attacker = boardRef._opponentsRefs.slotsContainer.GetElementAtIndex(i);
			defender = boardRef._playersRef.slotsContainer.GetElementAtIndex(i);
			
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
				if (!boardRef.isMultiplayer)
					d.TransferTo(boardRef._playersRef.removedDeck);
				else
					boardRef.SyncronizeTransferTo(d, boardRef._playersRef.removedDeck);
				
				continue;
			}
			
			d.body.SetStats(d.body.GetAttack(), newHp);
		}
	}
}
