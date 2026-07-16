using Godot;
using System;
using System.Net.Mime;

public partial class ButtonsContainer : VBoxContainer
{
	[Export] private Button _singlePlayerButton;
	[Export] private Button _multiplayerButton;
	[Export] private Button _settingsButton;
	[Export] private Button _quitButton;

	[Export] private Button _closeModal;

	[Export] private Panel _modalBackground;
	[Export] private VBoxContainer _multiplayerButtonsContainer;
	[Export] private Control _settingsPage;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_multiplayerButton.Pressed += OnMultiplayerPress;
		_settingsButton.Pressed += OnSettingsPress;
		_quitButton.Pressed += OnQuitPress;

		_closeModal.Pressed += () =>
		{
			_modalBackground.SetVisible(false);
			_settingsPage.SetVisible(false);
			_multiplayerButtonsContainer.SetVisible(false);
		};
	}


	private void OnSinglePlayerPress()
	{
		return;
		//GD.Load();
	}

	private void OnMultiplayerPress()
	{
		_modalBackground.SetVisible(true);
		_multiplayerButtonsContainer.SetVisible(true);
	}

	private void OnSettingsPress()
	{
		_modalBackground.SetVisible(true);
		_settingsPage.SetVisible(true);
	}

	private void OnQuitPress()
	{
		GetTree().Quit();
	}
}
