using Godot;
using System;
using System.Net.Http.Headers;

public partial class ScenesReferences : Node
{
	private PackedScene tutorialPackedScene = GD.Load<PackedScene>("res://Scenes/Tutorial.tscn");
	private PackedScene mainMenuPackedScene = GD.Load<PackedScene>("res://Scenes/UI/Menu/main_menu.tscn");
	private PackedScene matchPackedScene = GD.Load<PackedScene>("res://Scenes/Match/board.tscn");
	private PackedScene deckBuilderPackedScene = GD.Load<PackedScene>("res://Scenes/deck_builder.tscn");

	
	public enum ScenesID
	{
		MainMenu,
		Tutorial,
		FirstMatch,
		SinglePlayerMatch,
		MultiplayerMatch,
		deckBuilder,
	};

	public ScenesID currentScene;
	

	public void ChangeScene(ScenesID id)
	{
		if (currentScene == id) return;
		
		switch (id)
		{
			case ScenesID.MainMenu:
				var mainMenu = mainMenuPackedScene.Instantiate();
				if(mainMenu == null) return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(mainMenu);
				break;
			
			case ScenesID.Tutorial:
				var tutorial = tutorialPackedScene.Instantiate();
				if (tutorial == null) return;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(tutorial);
				break;
			
			case ScenesID.FirstMatch:
				var scene = matchPackedScene.Instantiate<BoardReferences>();
				if (scene == null) return;
				
				Mediator.Instance.GetTutorialDeck(scene._p1.creaturesDeck, "P1"); 
				Mediator.Instance.GetTokensDeck(scene._p1.tokensDeck, "P1");
				Mediator.Instance.GetTutorialDeck(scene._p2.creaturesDeck, "P2");
				Mediator.Instance.GetTokensDeck(scene._p2.tokensDeck, "P2");
				
				Mediator.Instance.GetTree().ChangeSceneToNode(scene);
				break;
			
			case ScenesID.SinglePlayerMatch:
				var match = matchPackedScene.Instantiate<BoardReferences>();
				if (match == null) return;
				
				match._p1.creaturesDeck =  Mediator.Instance.LoadPlayerDeck();
				Mediator.Instance.GetTokensDeck(match._p1.tokensDeck, "P1");
				
				Mediator.Instance.GetTutorialDeck(match._p2.creaturesDeck, "P2");
				Mediator.Instance.GetTokensDeck(match._p2.tokensDeck, "P2");
				
				Mediator.Instance.GetTree().ChangeSceneToNode(match);
				break;
			case ScenesID.deckBuilder:
				var deckBuilder = deckBuilderPackedScene.Instantiate<DeckBuilder>();
				if(deckBuilder == null) return;
				
				var deck = Mediator.Instance.LoadPlayerDeck();
				
				if(deck == null)
					Mediator.Instance.GetTutorialDeck(deckBuilder.currentDeck, "P1");
				else deckBuilder.currentDeck = deck;
				
				Mediator.Instance.GetTree().ChangeSceneToNode(deckBuilder);
				break;
			
			case ScenesID.MultiplayerMatch:
				var multiplayer =  matchPackedScene.Instantiate<BoardReferences>();
				if(multiplayer == null) return;
				
				//Usare i segnali per inviare il mazzo del giocatore quando viene 
				//effettuata la connessione
				break;
		}

		currentScene = id;
	}
}
