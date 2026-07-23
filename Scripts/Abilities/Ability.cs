using Godot;

public partial class Ability : Control
{
	private enum AbilitiesIcons
	{
		upArrow,
		downArrow,
		shield,
		sword,
		cards,
	}
	public AbilitiesManager.AbilitiesNames abilityName;
	[Export] private Control[] allIcons;


	public override void _Ready()
	{
		MouseEntered += () =>
		{
			GameManager.Instance.OnAbilityHover(abilityName);
		};
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb
			&& mb.ButtonIndex == MouseButton.Left
			&& mb.Pressed)
		{
			GameManager.Instance.OnAbilityClick(abilityName);
		}
	}

	public void HideIcons()
	{
		foreach (Control icon in allIcons)
		{
			icon.SetVisible(false);
		}
	}

	private void ChangeIcons(AbilitiesManager.AbilitiesNames newAbilityNames)
	{
		HideIcons();
		switch (newAbilityNames)
		{
			case AbilitiesManager.AbilitiesNames.attackBuff:
				allIcons[(int)AbilitiesIcons.sword].SetVisible(true);
				allIcons[(int)AbilitiesIcons.upArrow].SetVisible(true);
				break;
			
			case AbilitiesManager.AbilitiesNames.healthBuff:
				allIcons[(int)AbilitiesIcons.shield].SetVisible(true);
				allIcons[(int)AbilitiesIcons.upArrow].SetVisible(true);
				break;
			
			case AbilitiesManager.AbilitiesNames.draw1Card:
				allIcons[(int)AbilitiesIcons.cards].SetVisible(true);
				allIcons[(int)AbilitiesIcons.upArrow].SetVisible(true);
				break;
			
			//Temporaneo
			case AbilitiesManager.AbilitiesNames.draw1Token:
				allIcons[(int)AbilitiesIcons.upArrow].SetVisible(true);
				allIcons[(int)AbilitiesIcons.cards].SetVisible(true);
				break;
			
			case AbilitiesManager.AbilitiesNames.oppAttackNerf:
				allIcons[(int)AbilitiesIcons.sword].SetVisible(true);
				allIcons[(int)AbilitiesIcons.downArrow].SetVisible(true);
				break;
		}
	}
}
