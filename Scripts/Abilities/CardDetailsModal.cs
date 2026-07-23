using Godot;
using System;

public partial class CardDetailsModal : Control
{
	[Export] public Card _gigantCard;
	[Export] private Label _detailsLabel;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetCardDetailsModal(this);
	}

	public void UpdateDetails(string details)
	{
		_detailsLabel.Text = "";
		_detailsLabel.Text = details;
	}
}
