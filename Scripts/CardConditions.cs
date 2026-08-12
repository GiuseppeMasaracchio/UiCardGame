using Godot;
using System;

public partial class CardConditions : Node
{
	public enum ConditionsEnum
	{
		inDeck,
		inHand,
		onBoard,
		removed,
	}
	
	public ConditionsEnum currentCondition;

	public void Update(ConditionsEnum newState)
	{
		currentCondition = newState;
	}

}
