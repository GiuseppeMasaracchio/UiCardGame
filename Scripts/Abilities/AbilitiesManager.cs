using Godot;
using System;

public partial class AbilitiesManager : Control
{
	#region Abilities Definition
		public enum AbilitiesNames
		{
			attackBuff,
			oppAttackNerf,
			healthBuff,
			draw1Token,
			draw1Card,
		};
		
		public Godot.Collections.Dictionary<AbilitiesNames, int> abilitiesCost = new Godot.Collections.Dictionary<AbilitiesNames, int>()
		{
			{ AbilitiesNames.attackBuff , 1},
			{ AbilitiesNames.oppAttackNerf, 2},
			{ AbilitiesNames.healthBuff , 3},
			{ AbilitiesNames.draw1Token , 3},
			{ AbilitiesNames.draw1Card , 4},
		};
	#endregion

	private TestPlayerSide p1, p2;
	private Card _cardToActivate;

	
	public override void _Ready()
	{
		p1 = GameManager.Instance.GetPlayerRef(1);
		p2 = GameManager.Instance.GetPlayerRef(2);
	}

	
	
	public void CastAbility(AbilitiesNames abilityNames)
	{
		if (p1._manabar.mana < abilitiesCost[abilityNames]) return;
		switch (abilityNames)
		{
			case AbilitiesNames.draw1Card:
				Draw1Card();
				break;
			case AbilitiesNames.attackBuff:
				AttackBuff();
				break;
			case AbilitiesNames.healthBuff:
				HealthBuff();
				break;
			case  AbilitiesNames.draw1Token:
				Draw1Token();
				break;
			case AbilitiesNames.oppAttackNerf:
				OppAttackNerf(IsInGroup("P1") ? p2 : p1);
				break;
		}
	}

	public void Draw1Card()
	{
		p1._deck.TakeFirst().GetAdoptedFrom(p1._hand);
	}
	public void AttackBuff()
	{
		_cardToActivate.UpdateStats(_cardToActivate.GetAttack() + 1, _cardToActivate.GetHealth());
	}
	
	public void HealthBuff()
	{
		_cardToActivate.UpdateStats(_cardToActivate.GetAttack(),_cardToActivate.GetHealth() + 1);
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

	public void CardToActivate(Card c)
	{
		_cardToActivate = c;
	}

	public Card GetCardToActivate()
	{
		return _cardToActivate;
	}
}
