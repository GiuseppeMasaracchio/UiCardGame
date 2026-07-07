using Godot;
using System;

public partial class PassButton : Control
{
	[Export] public Label _label;
	[Export] private Panel[] _bars;
	[Export] public Timer _timer;

	//private int timeoutCount = 0;
	private int currentLastBar;
	private bool showRemaningTime = false;
	private Color barColor = Colors.White;


	public override void _Ready()
	{
		GameManager.Instance.SetPassButton(this);
		currentLastBar = _bars.Length - 1;
		_timer.Timeout += OnTimeout;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			GameManager.Instance.EndTurn();
		}
	}

	public override void _Process(double delta)	{
		if (showRemaningTime)
			_label.Text = (30-(int)delta).ToString();
	}

	private void OnTimeout()
	{
		HideOneBar();
		if(currentLastBar > 0) currentLastBar--;
		switch (currentLastBar)
		{
			case 8:
				ShowTimer();
				break;
			case 4:
				_label.Text = "30";
				barColor = Colors.Red;
				break;
			case 3:
				showRemaningTime = true;
				break;
			case 2:
				GameManager.Instance.EndTurn();
				showRemaningTime = false;
				break;
		}
	}

	private void HideOneBar()
	{
		foreach (Panel p in _bars)
			p.Modulate = barColor;
		
		_bars[currentLastBar].SetVisible(false);
	}

	private void ShowTimer()
	{
		// if (_label.LabelSettings == null)
		// 	_label.LabelSettings = new LabelSettings();
		
		//_label.LabelSettings.FontSize = 15;
		foreach(Panel p in  _bars)
		{
			p.Modulate = barColor;
			p.SetVisible(true);
		}
	}
	

	public void ResetTimer()
	{
		if (_timer == null || _label == null || _bars == null ||_bars.Length == 0) return;
		
		_timer.Stop();
		
		// if (_label.LabelSettings == null)
		// 	_label.LabelSettings = new LabelSettings();
		
		//_label.LabelSettings.FontSize = 80;
		_label.SetText("End Turn");
		barColor = Colors.White;

		foreach (Panel p in _bars)
		{
			p.Modulate = barColor;
			p.SetVisible(false);
		}
		_timer.Start();
	}
}
