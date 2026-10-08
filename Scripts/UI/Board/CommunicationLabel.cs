using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class CommunicationLabel : Control
{
	[Export] private Label _label; 
	[Export] private Timer _timer;

	private List<string> hintList = new List<string>();
	private bool _busy;

	private bool busy
	{
		get => _busy;
		set
		{
			if (_busy == value) return;

			_busy = value;
			
			if (value || hintList.Count == 0) return;
			
			NewHint(hintList[0]);
			hintList.RemoveAt(0);
		}
	}

	public async void NewHint(string hint)
	{
		if(busy)
		{
			hintList.Add(hint);
			return;
		}

		busy = true;
		_label.Text = "";
		SetVisible(true);

		foreach (char c in hint)
		{
			await Task.Delay(20);
			_label.Text += c;
		}
		
		await Task.Delay(300);
		SetVisible(false);
		_label.Text = "";
		busy = false;
	}

	private Vector2 offset = Vector2.Down * 50; 
	public void ShowDescription(Card owner, string description)
	{
		var position = owner.body._abilitiesContainer.GetGlobalPosition() - offset; 
		
		
		_label.Text = description;
		CallDeferred(MethodName.UpdatePosition, position);
		_label.CallDeferred(MethodName._SetGlobalPosition, position);
		SetVisible(true);
	}

	private void UpdatePosition(Vector2 position)
	{
		position += Vector2.Right * Mathf.CeilToInt(_label.Size.Length());
	}
	
	public void HideDescription()
	{
		SetVisible(false);
		_label.Text = "";
	}
}
