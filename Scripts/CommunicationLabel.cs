using Godot;
using System;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetCommunicationLabel(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public async void UpdateText(string newText, bool fadeout)
	{
		_label.Text = "";
		
		foreach (Char c in newText)
		{
			_timer.Start(.01f);
			await ToSignal(_timer, Timer.SignalName.Timeout);
			_label.Text += c;
		
			if(!IsVisible()) SetVisible(true);
		}

		if (!fadeout) return;
		_timer.Start(.4f);
		await ToSignal(_timer,  Timer.SignalName.Timeout);
		SetVisible(false);
		GameManager.Instance.PrintNewHint(null);
	}
}
