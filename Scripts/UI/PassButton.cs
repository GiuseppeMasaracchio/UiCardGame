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
		GameManager.Instance.SetPassButton(this);
		_timer.Timeout += OnTimeout;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			_container.HideAllBars();
			GameManager.Instance.OnPassButtonClick();
		}
	}

	private float timeLeft = 15f;
	public override void _Process(double delta)	{
		if (showRemaningTime)
		{
			timeLeft -= (float)delta;
			_label.SetText(Mathf.CeilToInt(timeLeft).ToString());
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
			case 10:
				_container.HideAllBars();
				_label.SetText("End Turn");
				showRemaningTime = false;
				GameManager.Instance.EndTurn();
				break;
		}
		timeoutCount++;
	}

	public void ResetTimer()
	{
		timeoutCount = 0;
		_container.ResetLastBarIndex();
		_label.SetText("End Turn");
		_container.ShowAllBars();
		_container.ChangeRemainingBarsColor(Colors.White);
		_timer.Start();
	}
	
}
