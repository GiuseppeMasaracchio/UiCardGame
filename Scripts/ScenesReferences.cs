using Godot;
using System;
using System.Net.Http.Headers;

public partial class ScenesReferences : Node
{
	private PackedScene tutorial = GD.Load<PackedScene>("res://Scenes/Tutorial.tscn");
	private PackedScene mainMenuScene = GD.Load<PackedScene>("res://Scenes/UI/Menu/main_menu.tscn");
	private PackedScene matchScene = GD.Load<PackedScene>("res://Scenes/Match/board.tscn");

	
	public enum ScenesID
	{
		MainMenu,
		Tutorial,
		FirstMatch,
		SinglePlayerMatch,
		MultiplayerMatch,
	};

	public ScenesID currentScene;
	

	public void ChangeScene(ScenesID id)
	{
		if (currentScene == id) return;
		
		switch (id)
		{
			case ScenesID.MainMenu:
				Mediator.Instance.GetTree().ChangeSceneToNode(mainMenuScene.Instantiate());
				break;
			
			case ScenesID.Tutorial:
				Mediator.Instance.GetTree().ChangeSceneToNode(tutorial.Instantiate());
				break;
			
			case ScenesID.FirstMatch:
				var scene = matchScene.Instantiate<BoardReferences>();
				if (scene == null) return;
				
				Mediator.Instance.GetTutorialDeck(scene._p1.creaturesDeck, "P1"); 
				Mediator.Instance.GetTokensDeck(scene._p1.tokensDeck, "P1");
				Mediator.Instance.GetTutorialDeck(scene._p2.creaturesDeck, "P2");
				Mediator.Instance.GetTokensDeck(scene._p2.tokensDeck, "P2");
				
				Mediator.Instance.GetTree().ChangeSceneToNode(scene);
				break;
			
			case ScenesID.SinglePlayerMatch:
				var match = matchScene.Instantiate<BoardReferences>();
				if (match == null) return;
				
				match._p1.creaturesDeck =  Mediator.Instance.LoadPlayerDeck();
				Mediator.Instance.GetTokensDeck(match._p1.tokensDeck, "P1");
				
				Mediator.Instance.GetTutorialDeck(match._p2.creaturesDeck, "P2");
				Mediator.Instance.GetTokensDeck(match._p2.tokensDeck, "P2");
				
				Mediator.Instance.GetTree().ChangeSceneToNode(match);
				break;
		}

		currentScene = id;
	}
}
