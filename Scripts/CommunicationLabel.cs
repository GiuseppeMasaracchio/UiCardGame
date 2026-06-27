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
		GameManager.Instance.InitCommunicationLabel(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public async void UpdateText(string newText)
	{
		foreach (Char c in newText)
		{
			await ToSignal(GetTree().CreateTimer(0.3f), SceneTreeTimer.SignalName.Timeout);
			_label.Text += c;
		}
	}
}
