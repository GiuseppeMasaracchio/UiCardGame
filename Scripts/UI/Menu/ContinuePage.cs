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

		_deckBuilderButton.Pressed += () => Mediator.Instance.NewScene(GameTypes.ScenesID.DeckBuilder);
		_singlePlayerButton.Pressed += () => Mediator.Instance.NewScene(GameTypes.ScenesID.SinglePlayerMatch);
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
		Godot.Collections.Dictionary<string, int> cardsData = new();
		//Non possono essere inviati tipi custom
		var packet = new Godot.Collections.Dictionary<string, Variant>(); 
		foreach (Card c in deck.cardArray)
		{
			cardsData.Clear();
			cardsData.Add("Attack", c.body.GetAttack());
			cardsData.Add("Health",  c.body.GetHealth());
			cardsData.Add("AbilityId", (int)c.body.currentAbility.currentAbilityInfo.id);
			
			packet.Add(c.GetName(), cardsData);
		}
		
		//Il server ha sempre ID = 1
		RpcId(1, nameof(ReceiveDeck), packet);
	}
	
	
	[Rpc(MultiplayerApi.RpcMode.AnyPeer)]
	private void ReceiveDeck(Godot.Collections.Dictionary<string, Variant> packet)
	{
		Godot.Collections.Dictionary<string, int> cards = new();
		GameTypes.CardInfo cardData;
		Card tempCard;
		Deck opponentsDeck = new();
		
		
		foreach (var kvp in packet)
		{
			cards = kvp.Value.As<Godot.Collections.Dictionary<string, int>>();
			
			if (!cards.ContainsKey("Attack")
			    || !cards.ContainsKey("Health")
			    || !cards.ContainsKey("AbilityId"))
				return;
			
			cardData.name = kvp.Key;
			cardData.attack = cards["Attack"];
			cardData.health = cards["Health"];
			cardData.abilityId = cards["AbilityId"];

			tempCard = Mediator.Instance.GenerateCard(cardData);
			
			tempCard.TransferTo(opponentsDeck);
			opponentsDeck.cardArray.Add(tempCard);
		}

		var playersDeck = new Deck();
		Mediator.Instance.LoadPlayerDeck(playersDeck);
		
		Mediator.Instance.SetMultiplayerScene(playersDeck, opponentsDeck);
	}
}
