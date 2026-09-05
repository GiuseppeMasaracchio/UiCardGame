using Godot;
using System;

public partial class PassButton : Control
{
	[Export] public Label _label;
	[Export] private BarsContainer _container;
	[Export] public Timer _timer;

	private int timeoutCount = 0;
	private bool showRemaningTime = false;

	public override void _Ready()
	{
		_timer.Timeout += OnTimeout;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			_container.HideAllBars();
			Mediator.Instance.OnPassButtonClick();
		}
	}

	private float timeLeft = 15f;
	private int timeShown;
	public override void _Process(double delta)	{
		if (showRemaningTime)
		{
			timeLeft -= (float)delta;
			timeShown = Mathf.CeilToInt(timeLeft);
			_label.SetText($"{timeShown}");
			if(timeShown == 0)
			{
				_container.Reset();
				_label.SetText("End Turn");
				showRemaningTime = false;
				timeLeft = 15f;
				Mediator.Instance.OnPassButtonClick();
			} 
		}
	}

	private void OnTimeout()
	{
		_container.Hide1Bar();
		switch (timeoutCount)
		{
			case 0:
				_container.ShowAllBars();
				break;
			case 4: //Metà barra
				_label.SetText("30");
				break;
			case 7:
				_container.ChangeRemainingBarsColor(Colors.Red);
				showRemaningTime = true;
				break;
		}
		timeoutCount++;
	}

	public void Reset()
	{
		timeoutCount = 0;
		showRemaningTime = false;
		_container.Reset();
		_label.SetText("End Turn");
		_timer.Start();
	}
}
