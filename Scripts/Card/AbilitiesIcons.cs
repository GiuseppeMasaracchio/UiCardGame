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

	public CardAbilities.AbilitiesEnum currentAbility;

	private CardAbilities.AbilitiesEnum _ca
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

	private void UpdateIcon(CardAbilities.AbilitiesEnum ability)
	{
		foreach(Control c in _icons)
			c.SetVisible(false);
		
		switch (ability)
		{
			case CardAbilities.AbilitiesEnum.buffAttack:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.sword].SetVisible(true);
				break;
			
			case CardAbilities.AbilitiesEnum.buffHealth:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.shield].SetVisible(true);
				break;
			
			case CardAbilities.AbilitiesEnum.drawCard:
				break;
			
			case CardAbilities.AbilitiesEnum.drawToken:
				break;
		}
	}
}
