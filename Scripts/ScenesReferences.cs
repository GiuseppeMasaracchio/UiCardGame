using Godot;
using System;
using System.Net.Http.Headers;

public partial class ScenesReferences : Node
{
	[Export] public PackedScene mainMenuScene;
	[Export] public PackedScene tutorialMatch;
	[Export] public PackedScene matchScene;

	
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
				currentScene = ScenesID.MainMenu;
				GetTree().ChangeSceneToNode(mainMenuScene.Instantiate());
				break;
			case ScenesID.SinglePlayerMatch:
				currentScene = ScenesID.SinglePlayerMatch;
				GetTree().ChangeSceneToNode(matchScene.Instantiate());
				break;
		}
	}
}
