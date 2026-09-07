using Godot;
using System;

public partial class CardBody : Node
{
	[Export] public GridContainer _abilitiesContainer;
	[ExportGroup("Labels")] 
	[Export] private Label _sacrificesLabel, _attackLabel, _healthLabel;
	
	private Vector2I startingStats;
	public Vector2I currentStats;
	public int sacrificesNeeded;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startingStats = currentStats;
		_abilitiesContainer.ChildEnteredTree += (Node n) =>
		{
			if (GetChildCount() < 1) 
				return;

			_abilitiesContainer.Columns = 2;
		};
	}

	public void SetAbilitiesButtonsInteractable(bool interactable)
	{
		foreach (Node n in _abilitiesContainer.GetChildren())
		{
			((Control)n).MouseFilter = interactable ? Control.MouseFilterEnum.Stop : Control.MouseFilterEnum.Ignore;
		}
	}

	public void SetAbility(AbilityButton button)
	{
		_abilitiesContainer.AddChild(button);
	}
	
	public void SetStats(int attack, int health)
	{
		currentStats.X = attack;
		currentStats.Y = health;

		_attackLabel.Text = currentStats.X.ToString();
		_healthLabel.Text = currentStats.Y.ToString();
	}

	public void SetSacrifices(int sacrifices)
	{
		sacrificesNeeded = sacrifices;
		
		for(int i = 0; i < sacrifices; i++)
			_sacrificesLabel.Text += "/";
	}

	public void Reset()
	{
		currentStats = startingStats;
	}

	public int GetAttack()
	{
		return currentStats.X;
	}

	public int GetHealth()
	{
		return  currentStats.Y;
	}

	public int GetSacrifices()
	{
		return  sacrificesNeeded;
	}
}