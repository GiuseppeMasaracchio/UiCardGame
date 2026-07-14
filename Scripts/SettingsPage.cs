using Godot;
using System;

public partial class SettingsPage : Control
{
	[Export] private Button _videoTab, _audioTab, _controlsTab;
	[Export] private BoxContainer _audioSettingsContainer, _videoSettingsContainer, _controlsSettingsContainer;

	[Export] private HSlider[] _audioSliders; //Non so come impostare gli sliders :D

	private BoxContainer lastVisibleContainer = null;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_audioTab.Pressed += OnAudioTabPress;
		_videoTab.Pressed += OnVideoTabPress;
		_controlsTab.Pressed += OnControlsTabPress;

		InitSliders();
	}

	private void InitSliders()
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

	private void OnControlsTabPress()
	{
		if (_controlsSettingsContainer.Visible) return;
		
		if (lastVisibleContainer != null) lastVisibleContainer.SetVisible(false);
		_controlsSettingsContainer.SetVisible(true);
		lastVisibleContainer = _controlsSettingsContainer;
	}
}
