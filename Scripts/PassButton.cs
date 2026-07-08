using Godot;
using System;

public partial class PassButton : Control
{
	[Export] public Label _label;
	[Export] private Panel[] _bars;
	[Export] public Timer _timer;

	private int currentLastBar = 1;
	private bool showRemaningTime = false;
	private Color barColor = Colors.White;


	public override void _Ready()
	{
		GameManager.Instance.SetPassButton(this);
		_timer.Timeout += OnTimeout;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			GameManager.Instance.OnPassButtonClick();
		}
	}

	private int timePassed;
	public override void _Process(double delta)	{
		if (showRemaningTime)
		{
			timePassed += (int)(delta * 200);
			_label.Text = (30-timePassed).ToString();
		}
	}

	private void OnTimeout()
	{
		HideOneBar();
		if(currentLastBar < _bars.Length) currentLastBar++;
		
		switch (currentLastBar)
		{
			case 2:
				ShowTimer();
				break;
			case 4:
				_label.Text = "30";
				barColor = Colors.Red;
				break;
			case 6:
				timePassed = 0;
				showRemaningTime = true;
				break;
			case 9:
				GameManager.Instance.EndTurn();
				//GameManager.Instance.SwitchTurn();
				showRemaningTime = false;
				break;
		}
	}

	private void HideOneBar()
	{
		foreach (Panel p in _bars)
			p.Modulate = barColor;
		
		_bars[^currentLastBar].SetVisible(false);
	}

	private void ShowTimer()
	{
		foreach (Panel p in _bars)
		{
			p.Modulate = barColor;
			p.SetVisible(true);
		}
		
	}
	
	public void ResetTimer()
	{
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
