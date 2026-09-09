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
		
		if (maxMana >= 0) 
			maxMana--;
		
		if(maxMana > currentMana) 
			currentMana = maxMana;
		
		UpdateLabel();
	}

	public void Refillmana()
	{
		// foreach (Panel b in _bars)
		// 	b.SetModulate(Colors.Aqua);
		for(currentMana = 0; currentMana < maxMana; currentMana++)
			_bars[currentMana].Modulate = Colors.Aqua;
		
		UpdateLabel();
	}

	public void SpendMana(int cost)
	{
		for (;currentMana == currentMana - cost; currentMana--)
			_bars[currentMana].Modulate = Colors.White;
		
		UpdateLabel();
	}

	private void UpdateLabel()
	{
		_label.Text = currentMana + "/" + maxMana;
	}
}
