// using Godot;
//
// public partial class Fighting (BoardReferences boardRef) : Node
// {
// 	private Card attacker, defender;
// 	public void Player1Fights()
// 	{
// 		for (int i = 0; i < 4; i++)
// 		{
// 			attacker = boardRef._p1.slotsContainer.GetCardAtIndex(i);
// 			if (attacker == null) 
// 				continue;
// 						
// 			defender = boardRef._p2.slotsContainer.GetCardAtIndex(i);
// 			if(defender == null)
// 			{
// 				boardRef._healthbar.DamagePlayer2(attacker.body.GetAttack());
// 				continue;
// 			}
//
// 			var newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
// 			if (newHealth <= 0)
// 			{
// 				defender.GetAdoptedFrom(boardRef._p2.removedDeck);
// 				continue;
// 			}
// 						
// 			defender.body.SetStats(defender.body.GetAttack(), newHealth);
// 		}
// 	}
//
// 	public void Player2Fights()
// 	{
// 		for (int i = 0; i < 4; i++)
// 		{
// 			attacker = boardRef._p2.slotsContainer.GetCardAtIndex(i);
// 			if (attacker == null) 
// 				continue;
// 					
// 			defender = boardRef._p1.slotsContainer.GetCardAtIndex(i);
// 			if (defender == null)
// 			{
// 				boardRef._healthbar.DamagePlayer1(attacker.body.GetAttack());
// 				continue;
// 			}
//
// 			int newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
// 			if (newHealth <= 0)
// 			{
// 				defender.GetAdoptedFrom(boardRef._p1.removedDeck);
// 				continue;
// 			}
// 					
// 			defender.body.SetStats(defender.body.GetAttack(), newHealth);
// 		}
// 	}
// }
