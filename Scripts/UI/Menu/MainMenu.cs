using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private MainMenuButtons _mainMenuButtons;
	[Export] private ScrollContainer _settingsPage;
	[Export] private Control _continuePage;
	[Export] private Button _backButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var decksData = Mediator.Instance.LoadPlayerDeck();
		InitializeButtons(decksData == null);
	}

	private void InitializeButtons(bool activateContinueButton)
	{
		_mainMenuButtons._newGameButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.FirstMatch);
		_mainMenuButtons._settingsButton.Pressed += OnSettingsButtonPress;
		_mainMenuButtons._quitButton.Pressed += () => GetTree().Quit();
	
		_mainMenuButtons._continueButton.Disabled = activateContinueButton;
		_mainMenuButtons._continueButton.Pressed += OnContinueButtonPressed;
			
		
		_backButton.Pressed += () =>
		{
			if(_settingsPage.IsVisible())
				Mediator.Instance.SaveSettingsData();
			
			_settingsPage.Visible = false;
			_backButton.Visible = false;
			_mainMenuButtons.Visible = true;
		};
	}

	private void OnContinueButtonPressed()
	{
		_mainMenuButtons.SetVisible(false);
		_settingsPage.SetVisible(false);
		
		_continuePage.SetVisible(true);
		_backButton.SetVisible(true);
	}
		

	private void OnSettingsButtonPress()
	{
		_mainMenuButtons.SetVisible(false);
		_continuePage.SetVisible(false);
		
		_settingsPage.SetVisible(true);
		_backButton.SetVisible(true);
	}
}
