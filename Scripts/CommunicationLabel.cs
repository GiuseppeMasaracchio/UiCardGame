using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;

	private List<string> stringList = new List<string>();
	private bool isBusy = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetCommunicationLabel(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void AddNewLine(string newString)
	{
		stringList.Add(newString);
		if(!isBusy) WriteTextWithFadeout(newString);
	}

	public async Task WriteText(string line)
	{
		SetVisible(true);
		_label.Text = "";

		isBusy = true;
		foreach (char c in line)
		{
			await Task.Delay(40);
			_label.Text += c;
		}

		isBusy = false;
	}

	private async Task WriteTextWithFadeout(string newText)
	{
		await WriteText(newText);

		await Task.Delay(100);
		_label.Text = "";
		SetVisible(false);
		GameManager.Instance.PrintNewHint(null);
	}
}
