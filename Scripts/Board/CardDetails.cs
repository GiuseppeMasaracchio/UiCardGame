using Godot;

public partial class CardDetails : NinePatchRect
{
	private Card _gCard;

	[Export] private Card _giantCard
	{
		get =>  _gCard;
		set
		{
			if (value == _gCard) return;
			
			SetVisible(value != null);
			_gCard = value;
		}
	}
	[Export] private Label _abilityDetailLabel;
	[Export] private Button _closeButton;

	public override void _Ready()
	{
		_closeButton.Pressed += () => SetGiantCard(null);
	}

	public void SetGiantCard(Card card)
	{
		_giantCard = card;
	}

	public Card GetGiantCard()
	{
		return _giantCard;
	}
	
	public void SetAbilityDescription(string description)
	{
		_abilityDetailLabel.Text = description;
	}
	
	public void ResetText()
	{
		_abilityDetailLabel.Text = "Select an ability";
	}
}
