using Godot;
using System;
using System.Net.Http.Headers;

public partial class ScenesReferences : Node
{
	private PackedScene mainMenuScene = GD.Load<PackedScene>("res://Scenes/UI/Menu/main_menu.tscn");
	private PackedScene matchScene = GD.Load<PackedScene>("res://Scenes/Match/board.tscn");

	
	public enum ScenesID
	{
		MainMenu,
		tutorialMatch,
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
			
			case ScenesID.tutorialMatch:
				var scene = matchScene.Instantiate<BoardReferences>();
				if (scene == null) return;
				
				scene._p1.creaturesDeck.cardArray = Mediator.Instance.GetTutorialDeck("P1");
				scene._p2.creaturesDeck.cardArray = Mediator.Instance.GetTutorialDeck("P2");
				Mediator.Instance.GetTree().ChangeSceneToNode(scene);
				break;
			
			case ScenesID.SinglePlayerMatch:
				Mediator.Instance.GetTree().ChangeSceneToNode(matchScene.Instantiate());
				break;
		}

		currentScene = id;
	}
}
