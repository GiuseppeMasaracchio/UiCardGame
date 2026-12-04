using Godot;
using System;

public partial class MultiplayerBoard : Control
{
    [Export] public PlayerReferences _playerRefs, _opponentRefs;
    [Export] private MultiplayerSynchronizer _synchronizer;
    
    [ExportGroup("UI")] [Export] public Healthbar _healthbar;
    [Export] public PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel, _abilityDetailsLabel;
    [Export] public SelectionArrow _selectionArrow;

    private bool isServer;
    
    public void InitCreaturesDecks(Deck player, Deck opponent)
    {
	    _playerRefs.SetCreaturesDeck(player);
	    _opponentRefs.SetCreaturesDeck(opponent);
	    
	    InitSynchronizer();
    }

    private void InitSynchronizer()
    {
	    var config = _synchronizer.GetReplicationConfig();
	    NodePath path;

	    foreach (var c in _playerRefs.creaturesDeck.cardArray)
	    {
		    path = new($"{c.GetPath()}:position");
		    if (!config.HasProperty(path))
			    config.AddProperty(path);
	    }

	    foreach (var c in _opponentRefs.creaturesDeck.cardArray)
	    {
		    path = new($"{c.GetPath()}:position");
		    if (!config.HasProperty(path))
			    config.AddProperty(path);
	    }

	    _synchronizer.SetMultiplayerAuthority(1);
	    Mediator.Instance.SetMultiplayerBoardRefrences(this);
    }

    //AdditionalScripts
    private SummonSystem summonSystem;
    private FightingSystem fightingSystem;
    
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}
	private void InitMultiplayerMatch()
	{
		isServer = Multiplayer.GetUniqueId() == 1;
		//summonSystem = new(this);
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
