using Godot;
using System;

public partial class SettingsPage : Control
{
	[Export] private Button _videoTab, _audioTab;
	
	[Export] private BoxContainer _videoSettingsContainer;
	[Export] private Control _audioSettingsContainer;

	[Export] private HSlider[] _audioSliders;
	[Export] private CheckButton _fullscreenToggle;
	[Export] private OptionButton _resolutionDropdown;
	
	private Control lastVisibleContainer = null;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_audioTab.Pressed += OnAudioTabPress;
		_videoTab.Pressed += OnVideoTabPress;

		InitAudioSliders();
	}
	private void InitAudioSliders()
	{
		_audioSliders[0].ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb((float)value));
		};

		_audioSliders[1].ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Music"), Mathf.LinearToDb((float)value));
		};

		_audioSliders[2].ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Effects"), Mathf.LinearToDb((float)value));
		};
	}

	private void InitVideoSettings()
	{
		_fullscreenToggle.Toggled += FullscreenToggleValueChange;
		_resolutionDropdown.ItemSelected += ResolutionDropdownValueChange;
	}
	
	#region Tabs Settings
		private void OnAudioTabPress()
		{
			if (_audioSettingsContainer.Visible) return;

			if (lastVisibleContainer != null) lastVisibleContainer.SetVisible(false);
			_audioSettingsContainer.SetVisible(true);
			lastVisibleContainer = _audioSettingsContainer;
		}

		private void OnVideoTabPress()
		{
			if (_videoSettingsContainer.Visible) return;
			
			if(lastVisibleContainer != null) lastVisibleContainer.SetVisible(false);
			_videoSettingsContainer.SetVisible(true);
			lastVisibleContainer = _videoSettingsContainer;
		}
	#endregion
	
	#region Video Settings

		private void FullscreenToggleValueChange(bool value)
		{
			DisplayServer.WindowSetMode(value ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
		}

		private void ResolutionDropdownValueChange(long index)
		{
			var resolution = _resolutionDropdown.GetItemText((int)index).Split("x");
			Vector2I newRes = new Vector2I(int.Parse(resolution[0]), int.Parse(resolution[1]));
			//Metodo 1
			//GetTree().Root.SetContentScaleSize(newRes);
			
			//Metodo 2
			GetWindow().SetContentScaleSize(newRes);
		}

		//Cosmetica (?)
	#endregion
}
