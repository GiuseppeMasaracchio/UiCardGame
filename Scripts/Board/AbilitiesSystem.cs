using Godot;
using System;

public partial class AbilitiesSystem (BoardReferences boardRef) : Node
{
	private Card owner;
	
	public void ActivateAbility(AbilitiesRef.AbilityInfo ability)
	{
		if (boardRef._p1.manabar.currentMana < ability.manaCost) return;

		owner = boardRef._cardDetails.GetGiantCard();
		if (owner == null) return;
		ability.Activate(owner, boardRef._p1, boardRef._p2);
	}
}
