using Godot;
using System;

public partial class Fighting : BoardReferences
{
    public void Player1Fights()
    {
        for (int i = 0; i < 4; i++)
        {
            attacker = _p1.slotsContainer.GetCardAtIndex(i);
            if (attacker == null) 
                continue;
					
            defender = _p2.slotsContainer.GetCardAtIndex(i);
            if(defender == null)
            {
                _healthbar.DamagePlayer2(attacker.body.GetAttack());
                continue;
            }

            var newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
            if (newHealth <= 0)
            {
                defender.GetAdoptedFrom(_p2.removedDeck);
                continue;
            }
					
            defender.body.SetStats(defender.body.GetAttack(), newHealth);
        }
    }

    public void Player2Fights()
    {
        for (int i = 0; i < 4; i++)
        {
            attacker = _p2.slotsContainer.GetCardAtIndex(i);
            if (attacker == null) 
                continue;
				
            defender = _p1.slotsContainer.GetCardAtIndex(i);
            if (defender == null)
            {
                _healthbar.DamagePlayer1(attacker.body.GetAttack());
                continue;
            }

            int newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
            if (newHealth <= 0)
            {
                defender.GetAdoptedFrom(_p1.removedDeck);
                continue;
            }
				
            defender.body.SetStats(defender.body.GetAttack(), newHealth);
        }
    }
}
