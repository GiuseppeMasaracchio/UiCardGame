using Godot;

public partial class AbilityIcon : Control
{
	[Export] public Godot.Collections.Array<Control> _icons = new();
	private enum IconsEnum
	{
		upArrow,
		downArrow,
		shield,
		sword,
		plus,
		cardDraw,
	};

	public AbilitiesRef.AbilityInfo currentAbility;
	private AbilitiesRef.AbilityInfo _cA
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
			Mediator.Instance.OnAbilityIconClick(this);
	}

	private void UpdateIcon(AbilitiesRef.AbilityID ability)
	{
		foreach(Control c in _icons)
			c.SetVisible(false);
		
		switch (ability)
		{
			case AbilitiesRef.AbilityID.buffAttack:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.sword].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.buffHealth:
				_icons[(int)IconsEnum.upArrow].SetVisible(true);
				_icons[(int)IconsEnum.shield].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.drawCreature:
				_icons[(int)IconsEnum.cardDraw].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.drawToken:
				_icons[(int)IconsEnum.cardDraw].SetVisible(true);
				break;
		}
	}
}
