using Godot;
using System;
using Godot.NativeInterop;

public partial class ContinuePage : Control
{
	[ExportGroup("FirstPage")] 
	[Export] private Button _deckBuilderButton;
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

		_deckBuilderButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.deckBuilder);
		_singlePlayerButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.SinglePlayerMatch);
		_multiplayerButton.Pressed += () => _secondPageContainer.SetVisible(true);

		_hostButton.Pressed += OnHostButtonPressed;
		_joinButton.Pressed += OnJoinButtonPressed;	
	}

	private void OnHostButtonPressed()
	{
		server = new ENetMultiplayerPeer();
		Error err = server.CreateServer(PORT, 2);
		if (err != Error.Ok)
		{
			GD.PrintErr($"Connection error: {err}");
			return;
		}
		Multiplayer.MultiplayerPeer = server;
	}

	private void OnJoinButtonPressed()
	{
		p2 = new ENetMultiplayerPeer();
		Error err = p2.CreateClient(IP_ADDRESS, PORT);
		if (err != Error.Ok)
		{
			GD.PrintErr($"Connection error: {err}");
			return;
		}
		Multiplayer.MultiplayerPeer = p2;
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer)]
	private void SendPlayersDeck(Deck deck)
	{
		//Non possono essere inviati tipi customù
		var packet = new Godot.Collections.Dictionary<string, Variant>(); 
		foreach (Card c in deck.cardArray)
		{
		}
		
		//Il server ha sempre ID = 1
		RpcId(1, nameof(RecieveDeck), packet);
	}

	private void RecieveDeck(Godot.Collections.Dictionary packet)
	{
		if (!Multiplayer.IsServer())
			return;
		
		
	}
}
