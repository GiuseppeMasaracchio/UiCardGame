using Godot;
using System;

public partial class CardStats : Node
{
	private Vector2I startingStats;
	public Vector2I currentStats;
	public int sacrificesNeeded;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startingStats = currentStats;
	}

	public void Update(int attack, int health)
	{
		currentStats.X = attack;
		currentStats.Y = health;
	}

	public void Reset()
	{
		currentStats = startingStats;
	}
}