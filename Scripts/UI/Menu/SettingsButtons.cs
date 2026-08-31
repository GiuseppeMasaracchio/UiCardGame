using Godot;
using System;

public partial class SettingsButtons : Control
{
	[Export] private Button _videoTab, _audioTab;
	
	[Export] private BoxContainer _videoSettingsContainer;
	[Export] private Control _audioSettingsContainer;

	
	private Control lastVisibleContainer = null;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_audioTab.Pressed += OnAudioTabPress;
		_videoTab.Pressed += OnVideoTabPress;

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
}
