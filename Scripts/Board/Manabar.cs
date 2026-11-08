using Godot;
using System;

public partial class Manabar : Control
{
	[Export] private Panel[] _bars;
	[Export] private Label _label;

	public int maxMana = 0, currentMana;
	public void IncreaseMaxMana()
	{
		if (maxMana >= _bars.Length)
			return;

		_bars[maxMana].SetVisible(true);
		maxMana++;

		UpdateLabel();
	}

	public void DecreaseMaxMana()
	{
		_bars[maxMana].SetVisible(false);
		
		if (maxMana >= 0) 
			maxMana--;
		
		if(maxMana > currentMana) 
			currentMana = maxMana;
		
		UpdateLabel();
	}

	public void Refillmana()
	{
		for(currentMana = 0; currentMana < maxMana; currentMana++)
			_bars[currentMana].Modulate = Colors.Aqua;
		
		UpdateLabel();
	}

	public void SpendMana(int cost)
	{
		if (cost < 0 || cost > currentMana)
			return;

		for (int i = 0; i < cost; i++)
		{
			currentMana--;
			_bars[currentMana].Modulate = Colors.White;
		}

		UpdateLabel();
	}

	private void UpdateLabel()
	{
		_label.Text = currentMana + "/" + maxMana;
	}
}
