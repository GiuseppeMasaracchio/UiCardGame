using Godot;
using System;

public partial class AudioSettings : Control
{
	[Export] private HSlider _masterSlider;
	[Export] private HSlider _musicSlider;
	[Export] private HSlider _fsxSlider;

	public override void _Ready()
	{
		_masterSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), Mathf.LinearToDb((float)value));
		};
		
		_musicSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Music"), Mathf.LinearToDb((float)value));
		};

		_fsxSlider.ValueChanged += (double value) =>
		{
			AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Effects"), Mathf.LinearToDb((float)value));
		};
	}
}
