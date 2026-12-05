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
		if (currentScene == id) 
			return;
		
		switch (id)
		{
			//MAIN MENU
			case GameTypes.ScenesID.MainMenu:
				var mainMenu = mainMenuPackedScene.Instantiate();
				if(mainMenu == null) 
					return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(mainMenu);
				break;
			
			//TUTORIAL
			case GameTypes.ScenesID.Tutorial:
				var tutorial = tutorialPackedScene.Instantiate();
				if (tutorial == null) 
					return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(tutorial);
				break;
			
			//FIRST MATCH
			case GameTypes.ScenesID.FirstMatch:
				var firstMatch = matchPackedScene.Instantiate<BoardReferences>();
				if (firstMatch == null) 
					return;
				
				
				Mediator.Instance.GetTutorialDeck(firstMatch._playersRef.creaturesDeck); 
				Mediator.Instance.GetTutorialDeck(firstMatch._opponentsRefs.creaturesDeck);
				
				Mediator.Instance.GetTree().ChangeSceneToNode(firstMatch);
				break;
			
			//SINGLE PLAYER
			case GameTypes.ScenesID.SinglePlayerMatch:
				var match = matchPackedScene.Instantiate<BoardReferences>();
				if (match == null) 
					return;
				
				Mediator.Instance.LoadPlayerDeck(match._playersRef.creaturesDeck);
				Mediator.Instance.GetTutorialDeck(match._opponentsRefs.creaturesDeck);

				match.isHardMode = true;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(match);
				break;
			
			//DECKBUILDER
			case GameTypes.ScenesID.DeckBuilder:
				var deckBuilder = deckBuilderPackedScene.Instantiate<DeckBuilder>();
				if(deckBuilder == null) 
					return;
				
				
				Mediator.Instance.LoadPlayerDeck(deckBuilder.resultDeck);
				
				if(deckBuilder.resultDeck.GetChildCount() == 0)
					Mediator.Instance.Debug(deckBuilder.resultDeck);
				
				Mediator.Instance.GetTree().ChangeSceneToNode(deckBuilder);
				break;
		}

		currentScene = id;
	}

	public void SetMultiplayerMatch(Deck playersDeck, Deck opponentsDeck)
	{
		var match = matchPackedScene.Instantiate<BoardReferences>();
		if (match == null) 
			return;


		match.isMultiplayer = true;
		
		match._playersRef.SetCreaturesDeck(playersDeck);
		match._opponentsRefs.SetCreaturesDeck(opponentsDeck);
		
		Mediator.Instance.GetTree().ChangeSceneToNode(match);
	}
}
