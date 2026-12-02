using Godot;
using System.Threading.Tasks;
using Godot.NativeInterop;

public partial class SelectionArrow : Path2D
{
	[Export] private Line2D _trail;
	[Export] private Sprite2D _head;
	
	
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
		
		Curve.SetPointOut(0, Vector2.One * 100);
		Curve.SetPointIn(1, Vector2.One * 100);
		
		_trail.Points = Curve.GetBakedPoints();
		
		_head.Position = endPosition;
		_head.FlipH = flipped;
	
		Visible = true;
	
		await Task.Delay(1000);
	
		Visible = false;
	}
}
