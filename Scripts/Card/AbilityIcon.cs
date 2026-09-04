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

	private AbilitiesRef.AbilityInfo _cA;
	public AbilitiesRef.AbilityInfo currentAbility
	{
		get => _cA;
		set
		{
			if (_cA.Equals(value)) return;
			UpdateIcon(value.id);
			_cA =  value;		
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
