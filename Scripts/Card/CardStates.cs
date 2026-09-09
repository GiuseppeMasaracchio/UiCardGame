using Godot;
using System;

public partial class CardStates : Node
{
	public enum StatesEnum
	{
		inDeck,
		inHand,
		onBoard,
		removed,
	}
	
	public StatesEnum CurrentState;

	public void Update(StatesEnum newState)
	{
		CurrentState = newState;
	}

}
