using Godot;
using System.Threading.Tasks;
using Godot.NativeInterop;

public partial class SelectionArrow : Path2D
{
	[Export] private Line2D _trail;
	[Export] private Sprite2D _head;

	private bool followCursor = false;

	public override void _PhysicsProcess(double delta)
	{
		if (!followCursor)
			return;
		
		Curve.SetPointPosition(1, GetGlobalMousePosition());
		_trail.Points = Curve.GetBakedPoints();
		_head.Position = Curve.GetPointPosition(1);
	}

	public void StartFollowingCursor(Card start)
	{
		var startPosition = CalculateCenter(start);
		Curve.AddPoint(startPosition);
		Curve.AddPoint(Vector2.Zero);
		followCursor = true;
	}

	public void StopFollowingCursor()
	{
		Curve.ClearPoints();
		_trail.ClearPoints();
		followCursor = false;
	}
	
	private Vector2 CalculateCenter(Control control)
	{
		return ToLocal(
			control.GetGlobalTransform() * (control.Size / 2f)
		);
	}
	
	public async Task SetNewPath(Control attacker, Control defender, bool flipped)
	{
		Vector2 startPosition = CalculateCenter(attacker);
		Vector2 endPosition = CalculateCenter(defender);
	
		Curve.ClearPoints();
	
		Curve.AddPoint(startPosition);
		Curve.AddPoint(endPosition);
		
		Curve.SetPointOut(0, Vector2.Up * 100);
		Curve.SetPointIn(1, Vector2.Up * 100);
		
		_trail.Points = Curve.GetBakedPoints();
		
		_head.Position = endPosition;
		_head.FlipH = flipped;
	
		Visible = true;
	
		await Task.Delay(1000);
	
		Visible = false;
	}
}
