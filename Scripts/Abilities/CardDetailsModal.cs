using Godot;
using System;

public partial class CardDetailsModal : Control
{
	[Export] public Card _gigantCard;
	[Export] private VBoxContainer _labelsContainer;
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GameManager.Instance.SetCardDetailsModal(this);
	}

	public void ShowAbilityDetail(AbilitiesManager.AbilitiesManualEntry ability)
	{
		ClearLabelsContainer();
		AddDetail(ability.description);
	}

	private void AddDetail(string details)
	{
		Label newLabel = new Label();
		newLabel.Theme = new Theme();
		newLabel.Theme.DefaultFontSize = 150;
		newLabel.Text = details;
		_labelsContainer.AddChild(newLabel);
	}

	private void ClearLabelsContainer()
	{
		var children = _labelsContainer.GetChildren();
		foreach (Node n in children)
			n.QueueFree();
	}
}
