using Godot;
using System;

public partial class Healthbar : Control
{
	[Export] private HBoxContainer _p1Hp, _p2Hp;

	public override void _Ready()
	{
		_p1Hp.ChildEnteredTree += (Node n) => ((Panel)n).Modulate = Colors.Blue;
		_p2Hp.ChildEnteredTree += (Node n) => ((Panel)n).Modulate = Colors.Red;

		_p1Hp.ChildExitingTree += (Node n) =>
		{
			if (GetChildCount() == 0)
				Mediator.Instance.EndMatch("P2");
		};

		_p2Hp.ChildExitingTree += (Node n) =>
		{
			if (GetChildCount() == 0)
				Mediator.Instance.EndMatch("P1");
		};
	}

	public void DamagePlayer1(int dmg)
	{
		int target = Mathf.Max(0, _p1Hp.GetChildCount() - dmg);
		
		for (int i = _p1Hp.GetChildCount() - 1; i > target; i--)
			_p1Hp.GetChild(i).Reparent(_p2Hp);
	}

	public void DamagePlayer2(int dmg)
	{
		int target = Mathf.Min(_p2Hp.GetChildCount(), dmg);
		
		for(int i = 0; i < target; i++)
			_p2Hp.GetChild(i).Reparent(_p1Hp);
	}
}
