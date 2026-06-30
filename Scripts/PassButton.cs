using Godot;
using System;

public partial class PassButton : Control
{
	[Export] public Label _label;
	[Export] private Panel[] _bars;
	[Export] public Timer _timer;

	private int timeoutCount = 0;
	private bool showTime = false;


	public override void _Ready()
	{
		//GameManager.Instance.InitManabar(this);
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			GameManager.Instance.Battle();
			//GameManager.Instance.EndTurn();
		}
	}

	public override void _Process(double delta)	{
		if (showTime)
			_label.Text = ((int)_timer.TimeLeft).ToString();
	}

	private void OnTimeout()
	{
		timeoutCount++;
		HideOneBar();
		if (timeoutCount == 2) _label.Text = "30";
		if (timeoutCount == 4) showTime = true;
		if(timeoutCount == 5) GameManager.Instance.EndTurn();
	}

	public void HideOneBar()
	{
		_bars[^1].SetVisible(false);
	}

	public void ShowTimer()
	{
		_label.LabelSettings.FontSize = 15;
		foreach(Panel p in  _bars)
			p.SetVisible(true);
	}

	public void ShowEndTurnButton()
	{
		_label.LabelSettings.FontSize = 6;
		_label.Text = "End Turn";
		foreach(Panel p in  _bars)
			p.SetVisible(false);
	}
}
