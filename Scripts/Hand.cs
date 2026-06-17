using Godot;
using System;

public partial class Hand : HBoxContainer
{
	public SlotsContainer _slotsContainer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitHand(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
