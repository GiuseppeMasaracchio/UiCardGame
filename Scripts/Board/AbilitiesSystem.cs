using Godot;

public partial class AbilitiesSystem(BoardReferences _boardRef) : Node
{
	public override void _Ready()
	{
	}

	public bool ActivateAbility(AbilitiesRef.AbilityInfo ability, Card owner)
	{
		if (owner == null) return false;
		if (owner.GetState() == CardStates.StatesEnum.inHand) return false;
		
		if (_boardRef._p1.manabar.currentMana < ability.manaCost)
		{
			_boardRef._communicationLabel.NewHint("Not enough mana");
			return false;
		}

		ability.Activate(owner, _boardRef._p1, _boardRef._p2);
		return true;
	}
}
