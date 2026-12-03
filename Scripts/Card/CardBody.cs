using Godot;
using System;
using System.Transactions;

public partial class CardBody : Node
{
	[Export] public GridContainer _abilitiesContainer;
	[ExportGroup("Labels")] 
	[Export] private Label _sacrificesLabel, _attackLabel, _healthLabel;
	
	private Vector2I startingStats;
	public Vector2I currentStats;
	public int sacrificesNeeded;
	public AbilityButton currentAbility;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startingStats = currentStats;
	}
	
	public void SetAbility(AbilityButton button)
	{
		if(_abilitiesContainer.GetChildCount() > 0)
			foreach (var node in _abilitiesContainer.GetChildren())
				node.QueueFree();
		
		currentAbility = button;
		_abilitiesContainer.AddChild(button);
	}
	
	public void SetStats(int attack, int health)
	{
		if(currentStats.X > startingStats.X)
			_attackLabel.AddThemeColorOverride("font_color", Colors.DarkGreen) ;
		if(currentStats.X < startingStats.X)
			_attackLabel.AddThemeColorOverride("font_color", Colors.DarkRed) ;
		if(currentStats.X == startingStats.X)
			_attackLabel.AddThemeColorOverride("font_color", Colors.Black);
		
		if(currentStats.Y > startingStats.Y)
			_healthLabel.AddThemeColorOverride("font_color", Colors.DarkGreen) ;
		if(currentStats.Y <  startingStats.Y)
			_healthLabel.AddThemeColorOverride("font_color", Colors.DarkRed) ;
		if(currentStats.Y == startingStats.Y)
			_attackLabel.AddThemeColorOverride("font_color", Colors.Black);
		
		currentStats.X = attack;
		currentStats.Y = health;

		_attackLabel.Text = currentStats.X.ToString();
		_healthLabel.Text = currentStats.Y.ToString();
	}

	public void SetSacrifices(int sacrifices)
	{
		sacrificesNeeded = sacrifices;
		
		_sacrificesLabel.Text = $"{sacrificesNeeded}";
	}

	public void Reset()
	{
		currentStats = startingStats;
		
		_attackLabel.Text = currentStats.X.ToString();
		_healthLabel.Text = currentStats.Y.ToString();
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

	public GameTypes.AbilityID GetAbilityId()
	{
		if (currentAbility == null
		    || currentAbility.currentAbilityInfo.Equals(null))
			return 0;
		return currentAbility.currentAbilityInfo.id;
	}
}