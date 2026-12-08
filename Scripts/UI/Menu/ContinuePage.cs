using Godot;
using System;
using Godot.NativeInterop;

public partial class ContinuePage : Control
{
	[Export] private Button _deckBuilderButton;
	[Export] private Button _singlePlayerButton;
	[Export] private Button _multiplayerButton;

	[Export] public VBoxContainer _firstPage;
	[Export] public MultiplayerPage _multiplayerPage;
	
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_multiplayerPage.IsVisible())
			_multiplayerPage.Hide();

		_deckBuilderButton.Pressed += () => Mediator.Instance.NewScene(GameTypes.ScenesID.DeckBuilder);
		_singlePlayerButton.Pressed += () => Mediator.Instance.NewScene(GameTypes.ScenesID.SinglePlayerMatch);
		_multiplayerButton.Pressed += () =>
		{
			_firstPage.Hide();
			
			_multiplayerPage.SetVisible(true);
		};
	}

}
