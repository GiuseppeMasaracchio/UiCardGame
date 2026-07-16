using Godot;
using System;

public partial class MultiplayerContainer : VBoxContainer
{
	[Export] private Button _hostButton, _joinButton;

	private ENetMultiplayerPeer server, p1, p2;

	private const string IP_ADDRESS = "localhost";
	private const int PORT = 40000;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	private void OnHostPress()
	{
		//Server
		server = new ENetMultiplayerPeer();
		server.CreateServer(PORT, 2);
		Multiplayer.MultiplayerPeer = server;
		//Client
		p2 = new ENetMultiplayerPeer();
		p2.CreateClient(IP_ADDRESS, PORT);
		Multiplayer.MultiplayerPeer = p2;
	}

	private void OnJoinPress()
	{
		//Client
		p1 = new ENetMultiplayerPeer();
		p1.CreateClient(IP_ADDRESS, PORT);
		Multiplayer.MultiplayerPeer = p1;
	}
}
