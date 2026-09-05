using Godot;
using System;

public partial class BarsContainer : Control
{
	[Export] private Panel[] _bars;
	public int currentLast;

	public override void _Ready()
	{
		currentLast = _bars.Length - 1;
	}

	public void Hide1Bar()
	{
		_bars[currentLast].SetVisible(false);
		if(currentLast > 0) currentLast--;
	}

	public void ChangeRemainingBarsColor(Color c)
	{
		foreach (var b in _bars)
			b.SetModulate(c);
	}

	public void HideAllBars()
	{
		foreach(Panel b in _bars)
			b.SetVisible(false);
	}

	public void ShowAllBars()
	{
		foreach(Panel bar in _bars)
			bar.SetVisible(true);
	}

	public void Reset()
	{
		currentLast = _bars.Length - 1;
		ChangeRemainingBarsColor(Colors.White);
		ShowAllBars();
	}
}
