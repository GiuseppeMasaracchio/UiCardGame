using Godot;
using Godot.Collections;

public partial class AbilityButton : Control
{
	[Export] private Label _manaLabel;
	[Export] public Godot.Collections.Array<Control> _icons = new Array<Control>();
	private enum IconsEnum
	{
		buffAttack,
		buffHealth,
		drawToken,
		drawCreature,
	};

	private AbilitiesRef.AbilityInfo _cA;
	public AbilitiesRef.AbilityInfo currentAbility
	{
		get => _cA;
		set
		{
			if (_cA.Equals(value)) return;
			UpdateManaCost(value.manaCost);
			UpdateIcon(value.id);
			_cA =  value;		
		}
	}

	public override void _Ready()
	{
		MouseEntered += () => Mediator.Instance.OnAbilityHovered(currentAbility.descritpion);
		MouseExited += () => Mediator.Instance.OnAbilityHoverStopped();
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb
		    && mb.ButtonIndex == MouseButton.Left
		    && mb.Pressed)
			
			Mediator.Instance.OnAbilityIconClick(currentAbility);
	}

	public void SetSelectable(bool selectable)
	{
		MouseFilter = selectable ? MouseFilterEnum.Stop : MouseFilterEnum.Pass;
	}

	private void UpdateManaCost(int cost)
	{
		_manaLabel.GetParent<Control>().SetVisible(true);
		_manaLabel.Text = $"{cost}";
	}

	private void UpdateIcon(AbilitiesRef.AbilityID ability)
	{
		switch (ability)
		{
			case AbilitiesRef.AbilityID.buffAttack:
				_icons[(int)IconsEnum.buffAttack].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.buffHealth:
				_icons[(int)IconsEnum.buffHealth].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.drawCreature:
				_icons[(int)IconsEnum.drawCreature].SetVisible(true);
				break;
			
			case AbilitiesRef.AbilityID.drawToken:
				_icons[(int)IconsEnum.drawToken].SetVisible(true);
				break;
		}
	}
}
