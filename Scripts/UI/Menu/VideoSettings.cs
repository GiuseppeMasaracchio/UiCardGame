using Godot;
using System;

public partial class VideoSettings : VBoxContainer
{
	[Export] private CheckButton _fullscreenToggle;
	[Export] private OptionButton _resolutionDropdown;

	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_fullscreenToggle.Toggled += FullscreenToggleValueChange;
		_resolutionDropdown.ItemSelected += ResolutionDropdownValueChange;
	}
	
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

}
