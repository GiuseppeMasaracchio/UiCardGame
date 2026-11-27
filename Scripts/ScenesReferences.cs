using Godot;


public partial class ScenesReferences : Node
{
	private PackedScene tutorialPackedScene = GD.Load<PackedScene>("res://Scenes/Tutorial.tscn");
	private PackedScene mainMenuPackedScene = GD.Load<PackedScene>("res://Scenes/UI/Menu/main_menu.tscn");
	private PackedScene matchPackedScene = GD.Load<PackedScene>("res://Scenes/Match/board.tscn");
	private PackedScene deckBuilderPackedScene = GD.Load<PackedScene>("res://Scenes/DeckBuilder/deck_builder.tscn");

	
	public GameTypes.ScenesID currentScene;
	

	public void ChangeScene(GameTypes.ScenesID id)
	{
		if (currentScene == id) return;
		
		switch (id)
		{
			case GameTypes.ScenesID.MainMenu:
				var mainMenu = mainMenuPackedScene.Instantiate();
				if(mainMenu == null) return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(mainMenu);
				break;
			
			case GameTypes.ScenesID.Tutorial:
				var tutorial = tutorialPackedScene.Instantiate();
				if (tutorial == null) return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(tutorial);
				break;
			
			case GameTypes.ScenesID.FirstMatch:
				var scene = matchPackedScene.Instantiate<BoardReferences>();
				if (scene == null) return;
				
				Mediator.Instance.GetTutorialDeck(scene._p1.creaturesDeck); 
				Mediator.Instance.GetTutorialDeck(scene._p2.creaturesDeck);
				
				Mediator.Instance.GetTree().ChangeSceneToNode(scene);
				break;
			
			case GameTypes.ScenesID.SinglePlayerMatch:
				var match = matchPackedScene.Instantiate<BoardReferences>();
				if (match == null) return;
				
				Mediator.Instance.LoadPlayerDeck(match._p1.creaturesDeck);
				
				Mediator.Instance.GetTutorialDeck(match._p2.creaturesDeck);

				match.isHardMode = true;
				Mediator.Instance.GetTree().ChangeSceneToNode(match);
				break;
			
			case GameTypes.ScenesID.DeckBuilder:
				var deckBuilder = deckBuilderPackedScene.Instantiate<DeckBuilder>();
				if(deckBuilder == null) return;
				
				Mediator.Instance.LoadPlayerDeck(deckBuilder.resultDeck);
				
				if(deckBuilder.resultDeck == null)
					Mediator.Instance.Debug(deckBuilder.resultDeck);
				
				Mediator.Instance.GetTree().ChangeSceneToNode(deckBuilder);
				break;
		}

		currentScene = id;
	}

	public void SetMultiplayerMatch(Deck playersDeck, Deck opponentsDeck)
	{
		var match = matchPackedScene.Instantiate<BoardReferences>();
		if (match == null) return;

		match.isMultiplayer = true;
		
		MultiplayerSynchronizer synchronizer = new();
		NodePath path;
		
		foreach (var c in playersDeck.cardArray)
		{
			path = new($"{c.GetPath()}:position");
			synchronizer.GetReplicationConfig().AddProperty(path);
		}
		
		foreach (var c in opponentsDeck.cardArray)
		{
			path = new($"{c.GetPath()}:position");
			synchronizer.GetReplicationConfig().AddProperty(path);
		}
		
		match.AddChild(synchronizer);
		match._p1.creaturesDeck =  playersDeck;
		match._p2.creaturesDeck =  opponentsDeck;
	}
}
