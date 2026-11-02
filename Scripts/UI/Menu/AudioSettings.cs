using Godot;
using System;

public partial class AudioSettings : Control
{
	[Export] private HSlider _masterSlider;
	[Export] private HSlider _musicSlider;
	[Export] private HSlider _fsxSlider;

	public override void _Ready()
	{
		var settingsData = Mediator.Instance.LoadSettingsData();

		if (settingsData != null)
		{
			_masterSlider = settingsData["MasterVolume"].As<HSlider>();
			_musicSlider = settingsData["MusicVolume"].As<HSlider>();
			_fsxSlider = settingsData["EffectsVolume"].As<HSlider>();
		}
		
		InitSliders();
	}

	private void InitSliders()
	{
		_masterSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb((float)value));
			Mediator.Instance.UpdateSetting("MasterVolume", _masterSlider);
		};
		
		_musicSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Music"), Mathf.LinearToDb((float)value));
			Mediator.Instance.UpdateSetting("MusicVolume", _musicSlider);
		};

		_fsxSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Effects"), Mathf.LinearToDb((float)value));
			Mediator.Instance.UpdateSetting("EffectsVolume", _fsxSlider);
		};
	}
}
