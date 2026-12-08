using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private MainMenuButtons _mainMenuButtons;
	[Export] private ScrollContainer _settingsPage;
	[Export] private ContinuePage _continuePage;
	[Export] private Button _backButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var decksData = new Deck();
		InitializeButtons(
			Mediator.Instance.LoadPlayerDeck(decksData)
			);
	}

	private void InitializeButtons(bool saveFound)
	{
		_mainMenuButtons._newGameButton.Pressed += () => Mediator.Instance.NewScene(GameTypes.ScenesID.Tutorial);
		_mainMenuButtons._settingsButton.Pressed += OnSettingsButtonPress;
		_mainMenuButtons._quitButton.Pressed += () => GetTree().Quit();
	
		_mainMenuButtons._continueButton.Disabled = !saveFound;
		_mainMenuButtons._continueButton.Pressed += OnContinueButtonPressed;
			
		
		_backButton.Pressed += () =>
		{
			if(_settingsPage.IsVisible())
				Mediator.Instance.SaveSettingsData();

			_continuePage.Visible = false;
			_continuePage._multiplayerPage.Visible = false;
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
		_continuePage._firstPage.SetVisible(true);
		_backButton.SetVisible(true);
	}
		

	private void OnSettingsButtonPress()
	{
		_mainMenuButtons.SetVisible(false);
		_continuePage.SetVisible(false);
		
		_settingsPage.SetVisible(true);
		_backButton.SetVisible(true);
	}
	
	private async System.Threading.Tasks.Task Debug()
	{
		var temp = new Deck();
		Mediator.Instance.Debug(temp);
		await Mediator.Instance.SavePlayerDeck(temp);
		Mediator.Instance.NewScene(GameTypes.ScenesID.DeckBuilder);
	}
}
