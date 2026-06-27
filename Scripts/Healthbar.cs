using Godot;
using System;

public partial class Healthbar : Control
{
	[Export] private HBoxContainer _p1Hp, _p2Hp;
	private int i = 1;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.InitHealthbar(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void P1TakesDamage(int dmg)
	{
		if(dmg > _p1Hp.GetChildCount()) dmg =  _p1Hp.GetChildCount();

		for (i = 1; i < dmg; i++)
		{
			((Panel)_p1Hp.GetChildren()[^i]).Modulate = Colors.Red;
			_p1Hp.GetChildren()[^i].Reparent(_p2Hp);
			//if (_p1Hp.GetChildCount() == 0) GameManager.Instance.P2Wins();
		}
	}

	public void P2TakesDamage(int dmg)
	{
		if(dmg > _p2Hp.GetChildCount()) dmg = _p2Hp.GetChildCount();
		for (i = 0; i < dmg; i++)
		{
			((Panel)_p2Hp.GetChild(i)).Modulate = Colors.Blue;
			_p2Hp.GetChild(i).Reparent(_p1Hp);
			//if(_p2Hp.GetChildCount() == 0) GameManager.Instance.P1Wins();
		}
	}
}
