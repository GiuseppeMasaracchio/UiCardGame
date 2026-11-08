using Godot;
using System;

public partial class Healthbar : Control
{
	[Export] private HBoxContainer _p1Hp, _p2Hp;

	public override void _Ready()
	{
		_p1Hp.ChildEnteredTree += (Node n) => ((Panel)n).Modulate = Colors.Blue;
		_p2Hp.ChildEnteredTree += (Node n) => ((Panel)n).Modulate = Colors.Red;
	}

	public void DamageP1(int dmg)
	{
		int target = Mathf.Min(_p1Hp.GetChildCount(), dmg);
		
		for(int i = 0; i < target; i++)
			_p1Hp.GetChild(0).Reparent(_p2Hp);
		
		if (_p1Hp.GetChildCount() <= 0)
			Mediator.Instance.EndMatch("P2");
	}

	public void DamageP2(int dmg)
	{
		int target = Mathf.Min(_p2Hp.GetChildCount(), dmg);
		
		for(int i = 0; i < target; i++)
			_p2Hp.GetChild(0).Reparent(_p1Hp);
		
		if (_p2Hp.GetChildCount() <= 0)
			Mediator.Instance.EndMatch("P1");
	}
}
