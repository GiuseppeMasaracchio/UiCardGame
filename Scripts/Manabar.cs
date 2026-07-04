using Godot;
using System;

public partial class Manabar : Control
{
	[Export] private Panel[] _bars;
	[Export] private Label _label;

	public int mana = 0;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitManabar(this);
	}
	
	public void AddEmptyMana()
	{
		_bars[mana].SetVisible(true);
		if(mana <= 4) mana++;
		_label.Text = mana.ToString();
	}

	public void Refillmana()
	{
		foreach (Panel b in _bars)
			b.SetModulate(Colors.Aqua);
	}

	public void UseMana(int manaUsed)
	{
		for (int i = 1; i < manaUsed; i++)
			_bars[^i].SetModulate(Colors.White);
	}

	public void RemoveMana()
	{
		_bars[mana].SetVisible(false);
		if(mana >= 0) mana--;
		_label.Text = mana.ToString();
	}
}
