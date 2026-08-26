using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;

	private List<string> hintList = new();
	private bool isBusy = false;

	public async void AddHint(string newHint)
	{
		hintList.Add(newHint);
	}
	
	public async void PrintHint()
	{
		if (isBusy) return;

		var tempList = hintList;
		
		isBusy = true;

		_label.Text = "";
		SetVisible(true);

		foreach (char c in tempList[0])
		{
			await Task.Delay(40);
			_label.Text += c;
		}
		hintList.RemoveAt(0);
		
		isBusy = false;
	}

	public async void PrintHintWithFadeout()
	{
		PrintHint();
		await Task.Delay(1000);
		SetVisible(false);
		_label.Text = "";
		
		if(hintList.Count > 0) PrintHintWithFadeout();
	}
}
