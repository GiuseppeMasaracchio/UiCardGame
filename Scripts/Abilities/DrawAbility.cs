using Godot;
using System;

public partial class DrawAbility : Label
{
	private AbilitiesManager _aManager;
	private int manaCost = 4;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_aManager = GetParent<AbilitiesManager>();
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
