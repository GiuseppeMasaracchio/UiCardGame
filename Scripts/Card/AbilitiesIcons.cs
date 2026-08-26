using Godot;
using System;

public partial class AbilitiesIcons : Control
{
	private enum IconsEnum
	{
		upArrow,
		downArrow,
		shield,
		sword,
		plus,
	};
	[Export] private Control[] _icons;

	public CardAbilities.AbilityID currentAbility;

	private CardAbilities.AbilityID _ca
	{
		get => currentAbility;
		set
		{
			if (currentAbility == value) return;
			UpdateIcon(value);
			currentAbility = value;
		}
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	private void UpdateIcon(CardAbilities.AbilityID ability)
	{
		foreach(Control c in _icons)
			c.SetVisible(false);
		
		switch (ability)
		{
			case CardAbilities.AbilityID.buffAttack:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.sword].SetVisible(true);
				break;
			
			case CardAbilities.AbilityID.buffHealth:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.shield].SetVisible(true);
				break;
			
			case CardAbilities.AbilityID.drawCard:
				break;
			
			case CardAbilities.AbilityID.drawToken:
				break;
		}
	}
}
