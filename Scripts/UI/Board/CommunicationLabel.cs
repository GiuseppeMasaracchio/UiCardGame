using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;

	private List<string> hList = new();
	public List<string> hintList
	{
		get => hList;
		set
		{
			if (hList == value) return;
			NextHint();
			hList = value;
		}
	}

	private async void NextHint()
	{
		
		_label.Text = "";
		SetVisible(true);

		foreach (char c in hintList[0])
		{
			_label.Text += c;
			await Task.Delay(40);
		}

		await Task.Delay(1000);
		SetVisible(false);
		_label.Text = "";
		
		hintList.RemoveAt(0);
		if(hintList.Count > 0) NextHint();
	}
}
