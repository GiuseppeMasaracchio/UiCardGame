using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;

	private List<string> hintList = new();
	private bool _busy;

	private bool busy
	{
		get => _busy;
		set
		{
			if (_busy == value) return;

			if (value || hintList.Count <= 0) return;
			NextHint(hintList[0]);
			hintList.RemoveAt(0);
			_busy = value;
		}
	}

	public async void NextHint(string hint)
	{
		if(busy) hintList.Add(hint);

		busy = true;
		_label.Text = "";
		SetVisible(true);

		foreach (char c in hint)
		{
			await Task.Delay(40);
			_label.Text += c;
		}
		
		await Task.Delay(1000);
		SetVisible(false);
		_label.Text = "";
		busy = false;
	}
}
