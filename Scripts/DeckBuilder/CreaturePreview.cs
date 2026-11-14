using Godot;

public partial class CreaturePreview: NinePatchRect
{
	[Export] private Label _label;
	[Export] public Vector2 cardOffset;

	private DeckBuilder _builder;
	public Card _creature;

	public void Initialize(DeckBuilder builder)
	{
		_builder = builder;
	}
	
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb 
		    && mb.ButtonIndex == MouseButton.Left 
		    && mb.Pressed)
		{
			_builder.RemoveEntry(this);
		}
	}

	public override void _Ready()
	{
		MouseEntered += OnMouseEntered;
		MouseExited += () => _creature.Hide();
	}

	private void OnMouseEntered()
	{
		var position = GetGlobalRect().GetCenter() + cardOffset;
		_creature.SetGlobalPosition(position);
		
		//Controllo se è visibile
		var viewportBorder = GetViewport().GetVisibleRect();
		var creatureBorder = _creature.GetGlobalRect();

		if (creatureBorder.Position.Y > GetViewport().GetVisibleRect().GetCenter().Y
		    && creatureBorder.Position.Y + creatureBorder.Size.Y > viewportBorder.Position.Y)
			position.Y -= creatureBorder.Size.Y; 

		if(creatureBorder.Position.Y < GetViewport().GetVisibleRect().GetCenter().Y
		   && creatureBorder.Position.Y < viewportBorder.Position.Y)
			position.Y += creatureBorder.Size.Y;
		
		_creature.SetGlobalPosition(position);
		
		_creature.Show();
	}

	public void SetNewPreview(Card creature)
	{
		_label.Text = creature.GetCreaturesName();
		creature.ShowBack(false);
		creature.TransferTo(this);
		creature.Hide();
		_creature = creature;
	}	
}
