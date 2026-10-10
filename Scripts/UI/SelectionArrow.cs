using Godot;
using System;

public partial class SelectionArrow : Path2D
{
	[Export] private Line2D trail;
	[Export] private Sprite2D head;
	

	public void SetNewPath(Vector2 startPosition, Vector2 endPosition)
	{
		Curve.AddPoint(startPosition, endPosition);
		trail.Points = null;
		
		foreach(var point in Curve.GetBakedPoints())
			trail.AddPoint(point);
		
		head.SetGlobalPosition(trail.Points[-1]);
		
		SetCurve(Curve);
	}
}
