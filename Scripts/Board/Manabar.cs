using Godot;
using System;

public partial class Manabar : Control
{
	[Export] private Panel[] _bars;
	[Export] private Label _label;

	public int maxMana = 0, currentMana;
	public void IncreaseMaxMana()
	{
		_bars[maxMana].SetVisible(true);
		if(maxMana < 4) maxMana++;
		UpdateLabel();
	}

	public void DecreaseMaxMana()
	{
		_bars[maxMana].SetVisible(false);
		if (maxMana >= 0) maxMana--;
		UpdateLabel();
	}

	public void Refillmana()
	{
		foreach (Panel b in _bars)
			b.SetModulate(Colors.Aqua);
		currentMana = maxMana;
		UpdateLabel();
	}

	public void SpendMana(int cost)
	{
		for (int i = currentMana; i > cost; i--)
			_bars[i].SetModulate(Colors.White);
		
		currentMana -= cost;
		UpdateLabel();
	}

	private void UpdateLabel()
	{
		_label.Text = currentMana + "/" + maxMana;
	}
}
