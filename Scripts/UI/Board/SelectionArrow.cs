using Godot;
using System.Threading.Tasks;

public partial class SelectionArrow : Path2D
{
	[Export] private Line2D _trail;
	[Export] private Sprite2D _head;

	private Vector2 localStartPosition, localEndPosition;


	public async Task SetNewPath(Vector2 startPosition, Vector2 endPosition, bool flipped)
	{
		SetVisible(true);
		
		Curve.ClearPoints();
		
		localStartPosition = ToLocal(startPosition);
		localEndPosition = ToLocal(endPosition);
		
		Curve.AddPoint(localStartPosition);
		//Curve.SetPointIn(0, Vector2.Left * 1000);
		
		Curve.AddPoint(localEndPosition);
		//Curve.SetPointIn(1, Vector2.Left * 1000);
		
		//Aggiungi la scia
		_trail.ClearPoints();
		foreach (var point in Curve.GetBakedPoints())
		{
			Vector2 globalPoint = ToGlobal(point);
			_trail.AddPoint(globalPoint);
		}
		
		
		// var idx = _trail.GetPointCount() - 1;
		// var endPosiiton = _trail.GetPointPosition(idx);
		// var globalEndPosition = _trail.ToGlobal(endPosiiton);
		_head.FlipV = flipped;
		_head.SetGlobalPosition(endPosition);

		await Task.Delay(1000);
		SetVisible(false);
	}
}
