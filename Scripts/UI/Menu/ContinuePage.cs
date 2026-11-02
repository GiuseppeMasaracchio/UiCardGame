using Godot;
using System;

public partial class ContinuePage : Control
{
	[ExportGroup("FirstPage")] 
	[Export] private Button _singlePlayerButton;
	[Export] private Button _multiplayerButton;
	[ExportGroup("SecondPage")] 
	[Export] private VBoxContainer _secondPageContainer;
	[Export] private Button _hostButton;
	[Export] private Button _joinButton;
	
	//Multiplayer params
	private ENetMultiplayerPeer server, p1, p2;
	private const string IP_ADDRESS = "localhost";
	private const int PORT = 40000;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_secondPageContainer.IsVisible())
			_secondPageContainer.Hide();

		_singlePlayerButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.SinglePlayerMatch);
		_multiplayerButton.Pressed += () => _secondPageContainer.SetVisible(true);

		_hostButton.Pressed += OnHostButtonPressed;
		_joinButton.Pressed += OnJoinButtonPressed;	
	}

	private void OnHostButtonPressed()
	{
		//Init server
		server = new ENetMultiplayerPeer();
		server.CreateServer(PORT, 2);
		Multiplayer.MultiplayerPeer = server;
		
		//Init p1
		p1 = new ENetMultiplayerPeer();
		p1.CreateClient(IP_ADDRESS, PORT);
		Multiplayer.MultiplayerPeer = p1;
	}

	private void OnJoinButtonPressed()
	{
		p2 = new ENetMultiplayerPeer();
		p2.CreateClient(IP_ADDRESS, PORT);
		Multiplayer.MultiplayerPeer = p2;
	}
	
}
