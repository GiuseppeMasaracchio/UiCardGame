using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private MainMenuButtons _mainMenuButtons;
	[Export] private SettingsButtons _settingsButtons;
	[Export] private Button _backButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_mainMenuButtons._newGameButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.tutorialMatch);
		_mainMenuButtons._settingsButton.Pressed += OpenSettings;
		_mainMenuButtons._quitButton.Pressed += () => GetTree().Quit();
		//if(!data)
			_mainMenuButtons._continueButton.Disabled = true;
			
		
		_backButton.Pressed += () =>
		{
			_settingsButtons.Visible = false;
			_backButton.Visible = false;
			_mainMenuButtons.Visible = true;
		};
	}


	private void OpenSettings()
	{
		_mainMenuButtons.Visible = false;
		_backButton.Visible = true;
		_settingsButtons.Visible = true;
	}
}
