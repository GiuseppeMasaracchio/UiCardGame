using Godot;
using System;
using System.Runtime.Intrinsics;

public partial class SelectionArrow : Path2D
{
	[Export] private Line2D trail;
	[Export] private Sprite2D head;

	private Vector2 startPoint, endPoint;


	private bool beginAnimation = false;
	private Vector2 endPositionAnimation;
	public override void _Process(double delta)
	{
		if (!beginAnimation) return;

		endPositionAnimation = new Vector2(
			Mathf.Lerp(startPoint.X, endPoint.Y, 0.5f)
			,Mathf.Lerp(startPoint.Y, endPoint.Y, 0.5f) 
			);
		Curve.SetPointPosition(1, endPositionAnimation);
		foreach(var point in Curve.GetBakedPoints())
			trail.AddPoint(point);

		int lastIdx = trail.GetPointCount() - 1;
		head.SetGlobalPosition(trail.ToGlobal(
				trail.GetPointPosition(lastIdx)
			)
		);
		
		beginAnimation = false;
	}
	
	public void SetNewPath(Vector2 startPosition, Vector2 endPosition)
	{
		startPoint = startPosition;
		endPoint = endPosition;
		
		
		//Duplica per non sovrascrivere risorse
		Curve = (Curve2D)Curve.Duplicate();
		
		Curve.AddPoint(startPosition);
		Curve.AddPoint(endPosition);
		//Aggiunge la curvatura alla linea
		Curve.SetPointIn(1, new Vector2(-200, -25));
		
		trail.ClearPoints();

		beginAnimation = true;
	}
}
