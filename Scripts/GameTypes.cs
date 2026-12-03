using System;
using Godot;

public partial class GameTypes : Node
{
	public struct CardInfo(string _name, int _attack, int _health, int _abilityId)
	{
		public string name = _name;
		public int attack = _attack;
		public int health = _health;
		public int abilityId = _abilityId;
	};
	
	public enum CardStates
	{
		inDeck,
		inHand,
		onBoard,
		removed,
	}
	public enum DeckTypes
	{
		creatures,
		tokens,
		removed,
		fusions
	};
	
	public enum AbilityID
	{
		nothing,
		buffAttack,
		buffHealth,
		drawToken,
		drawCreature,
	}
	
	public enum AbilityIcon
	{
		buffAttack,
		buffHealth,
		drawToken,
		drawCreature,
	};
	
	public record struct AbilityInfo(AbilityID _id, int _manaCost, string _description, int _minSacrifices, 
		Action<Card,  PlayerReferences, PlayerReferences> _activate)
	{
		public AbilityID id = _id;
		public int manaCost = _manaCost;
		public string descritpion = _description;
		public int minSacrifices = _minSacrifices;
		public readonly Action<Card, PlayerReferences, PlayerReferences> Activate = _activate;
	}
	
	public enum ScenesID
	{
		MainMenu,
		Tutorial,
		FirstMatch,
		SinglePlayerMatch,
		DeckBuilder,
	};

	public enum AudioID
	{
		cardPlayed,
		cardRemoved,
		cardDrawn,
	}

}
