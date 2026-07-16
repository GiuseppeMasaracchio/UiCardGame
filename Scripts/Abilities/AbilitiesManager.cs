using Godot;
using System;

public partial class AbilitiesManager : VBoxContainer
{
	public enum AbilitiesEnum
	{
		attackBuff,
		oppAttackNerf,
		healthBuff,
		draw1Token,
		draw1Card,
	};

	[Export] private Card _card;
	
	private TestPlayerSide p1, p2;

	public override void _Ready()
	{
		p1 = GameManager.Instance.GetPlayerRef(1);
		p2 = GameManager.Instance.GetPlayerRef(2);
	}

	public void ActivateAbility(AbilitiesEnum ability, int cost)
	{
		if (p1._manabar.mana < cost) return;
		switch (ability)
		{
			case AbilitiesEnum.draw1Card:
				Draw1Card();
				break;
			case AbilitiesEnum.attackBuff:
				AttackBuff();
				break;
			case AbilitiesEnum.healthBuff:
				HealthBuff();
				break;
			case  AbilitiesEnum.draw1Token:
				Draw1Token();
				break;
		}
	}

	public void Draw1Card()
	{
		p1._deck.TakeFirst().GetAdoptedFrom(p1._hand);
	}
	public void AttackBuff()
	{
		_card.UpdateStats(_card.GetAttack() + 1, _card.GetHealth());
	}

	public void HealthBuff()
	{
		_card.UpdateStats(_card.GetAttack(),_card.GetHealth() + 1);
	}

	public void Draw1Token()
	{
		p1._tokensDeck.TakeFirst().GetAdoptedFrom(p1._hand);
	}

	public void OppAttackNerf(TestPlayerSide oppRef)
	{
		int index = GetParent().GetIndex();
		Card tempCard = oppRef._slotsContainer.GetCardInSlot(4-index);
		if (tempCard == null) return;
		tempCard.UpdateStats(tempCard.GetAttack() - 1, tempCard.GetHealth());
	}
}
