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
		DisplayServer.WindowSetMode(value ? 
			DisplayServer.WindowMode.Fullscreen 
			: DisplayServer.WindowMode.Windowed);
	}

	private void ResolutionDropdownValueChange(long index)
	{
		var resolution = _resolutionDropdown.GetItemText((int)index).Split("×");
		Vector2I newRes = new Vector2I(int.Parse(resolution[0]), int.Parse(resolution[1]));
		
		if(DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen)
			//Scala gli item dentro la vewport senza scalare la viewport
			GetWindow().SetContentScaleSize(newRes);
		else
			GetWindow().SetSize(newRes);
	}

}
