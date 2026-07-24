using Godot;
using System;
using System.Collections.Generic;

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

		public struct AbilitiesManualEntry
		{
			public AbilitiesNames name;
			public int cost;
			public string description;

			public AbilitiesManualEntry(AbilitiesNames n, int c, string d)
			{
				name = n;
				cost = c;
				description = d;
			}
		}
		
		List<AbilitiesManualEntry> abilitiesInfo = new List<AbilitiesManualEntry>();
		private void FillAbilitiesList()
		{
			abilitiesInfo.Add( new AbilitiesManualEntry(AbilitiesNames.attackBuff, 2, "Aumenta di 1 l'attacco della carta"));
			abilitiesInfo.Add(new AbilitiesManualEntry(AbilitiesNames.oppAttackNerf, 3, "Pesca 1 carta dal mazzo dei token"));
			abilitiesInfo.Add(new AbilitiesManualEntry(AbilitiesNames.healthBuff, 3, "Aumenta di 1 la salute della carta"));
			abilitiesInfo.Add(new AbilitiesManualEntry(AbilitiesNames.draw1Token, 3, "Pesca 1 carta dal mazzo dei token"));
			abilitiesInfo.Add(new AbilitiesManualEntry(AbilitiesNames.draw1Card, 4, "Pesca 1 carta dal mazzo"));
		}
		
		private AbilitiesManualEntry hoveredAbility;

		private PackedScene _abilityButtonScene = GD.Load<PackedScene>("res://Abilities/AbilitiesButton.tscn");
	#endregion

	private TestPlayerSide p1, p2;
	public Card _cardToActivate;
	public CardDetailsModal detailsModal;

	
	public override void _Ready()
	{
		p1 = GameManager.Instance.GetPlayerRef(1);
		p2 = GameManager.Instance.GetPlayerRef(2);
		
		FillAbilitiesList();
	}

	public void AddAbilityToCard(Card c, AbilitiesNames ability)
	{
		
	}
	
	public void ShowDetailsModal(Card c)
	{
		if (detailsModal == null) return;
		
		if (detailsModal.IsVisible()) return;

		_cardToActivate = c;
		detailsModal._gigantCard = c;
		detailsModal.UpdateDetails(hoveredAbility.description);
		detailsModal.SetVisible(true);
	}

	public void HideDetailsModal()
	{
		if (detailsModal == null) return;
		
		_cardToActivate = null;
		detailsModal._gigantCard = null;
		detailsModal.SetVisible(false);
	}
	
	public void CastAbility(AbilitiesNames abilityNames)
	{
		if (p1 == null || p1._manabar == null) return;
		
		if (p1._manabar.maxMana < abilitiesInfo[(int)abilityNames].cost)
		{
			GameManager.Instance.PrintNewHint("Non hai abbastanza mana");
			return;
		}
		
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
		p1._manabar.SpendMana(abilitiesInfo[(int)abilityNames].cost);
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

	public void SetHoveredAbility(AbilitiesNames ability)
	{
		hoveredAbility = abilitiesInfo[(int)ability];
	}
}
