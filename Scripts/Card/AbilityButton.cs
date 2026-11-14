using Godot;
using Godot.Collections;

public partial class AbilityButton : Control
{
	[Export] private Label _manaLabel;
	[Export] public Array<Control> _icons = new ();
	
	private Card _owner;
	
	

	private GameTypes.AbilityInfo _cA;
	public GameTypes.AbilityInfo currentAbilityInfo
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
		MouseEntered += () => Mediator.Instance.OnAbilityHovered(_owner, currentAbilityInfo.descritpion);
		MouseExited += () => Mediator.Instance.OnAbilityUnhovered();
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb
		    && mb.ButtonIndex == MouseButton.Left
		    && mb.Pressed)
			
			Mediator.Instance.OnAbilityIconClick(currentAbilityInfo, _owner);
	}

	public void SetOwner(Card owner)
	{
		_owner = owner;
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

	private void UpdateIcon(GameTypes.AbilityID ability)
	{
		foreach(var i in _icons)
			i.SetVisible(false);
		
		switch (ability)
		{
			case GameTypes.AbilityID.buffAttack:
				_icons[(int)GameTypes.AbilityIcon.buffAttack].SetVisible(true);
				break;
			
			case GameTypes.AbilityID.buffHealth:
				_icons[(int)GameTypes.AbilityIcon.buffHealth].SetVisible(true);
				break;
			
			case GameTypes.AbilityID.drawCreature:
				_icons[(int)GameTypes.AbilityIcon.drawCreature].SetVisible(true);
				break;
			
			case GameTypes.AbilityID.drawToken:
				_icons[(int)GameTypes.AbilityIcon.drawToken].SetVisible(true);
				break;
		}
	}
}
