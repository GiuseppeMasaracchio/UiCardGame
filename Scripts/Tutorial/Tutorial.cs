using Godot;
using System;

public partial class Tutorial : NinePatchRect
{
	[Export] private Control _cardLayout;
	[Export] private Control _boardLayout;
	[Export] private Button _skipButton;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_skipButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.FirstMatch);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
