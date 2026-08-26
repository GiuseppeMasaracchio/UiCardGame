using Godot;
using System;

public partial class Healthbar : Control
{
	[Export] private HBoxContainer _p1Hp, _p2Hp;

	public override void _Ready()
	{
		_p1Hp.ChildEnteredTree += (Node n) =>
		{
			Panel p = (Panel)n;
			p.Modulate = Colors.Blue;
		};

		_p2Hp.ChildEnteredTree += (Node n) =>
		{
			Panel p = (Panel)n;
			p.Modulate = Colors.Red;
		};
	}

	public void AttackPlayer1(int dmg)
	{
		int target = Mathf.Max(0, _p1Hp.GetChildCount() - dmg);
		
		for (int i = _p1Hp.GetChildCount() - 1; i > target; i--)
			_p1Hp.GetChild(i).Reparent(_p2Hp);

		//if (_p1Hp.GetChildCount() == 0) GameManager.Instance.GameOver("P2");
	}

	public void AttackPlayer2(int dmg)
	{
		int target = Mathf.Min(_p2Hp.GetChildCount(), dmg);
		
		for(int i = 0; i < target; i++)
			_p2Hp.GetChild(i).Reparent(_p1Hp);

		//if (_p2Hp.GetChildCount() == 0) GameManager.Instance.GameOver("P1");
	}
}
