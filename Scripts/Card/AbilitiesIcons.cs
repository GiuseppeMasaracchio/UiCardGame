using Godot;
using System;
using System.Collections.Generic;

public partial class AbilityIcon : Control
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

	public CardAbilities.AbilityInfo currentAbility;

	private CardAbilities.AbilityInfo _cA
	{
		get => currentAbility;
		set
		{
			if (currentAbility.Equals(value)) return;
			currentAbility = value;
			UpdateIcon(currentAbility.id);
		}
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb
		    && mb.ButtonIndex == MouseButton.Left
		    && mb.Pressed)
			Mediator.Instance.OnAbilityClick(this);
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
			
			case CardAbilities.AbilityID.drawCreature:
				break;
			
			case CardAbilities.AbilityID.drawToken:
				break;
		}
	}
}
