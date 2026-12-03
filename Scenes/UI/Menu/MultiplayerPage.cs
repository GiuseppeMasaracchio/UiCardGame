
using Godot;

public partial class MultiplayerPage : VBoxContainer
{
    [Export] private Button _hostButton;
    [Export] private Button _joinButton;

    private const string IP_ADDRESS = "localhost";
    private const int PORT = 40000;

    private Deck playersDeck,opponentsDeck;


    public override void _Ready()
    {
        _hostButton.Pressed += OnHostButtonPressed;
        _joinButton.Pressed += OnJoinButtonPressed;

        Multiplayer.PeerConnected += OnClientConnected;
    }

    private void DisableButtons()
    {
        _hostButton.Disabled = true;
        _joinButton.Disabled = true;
    }

    private void OnHostButtonPressed()
    {
        playersDeck = new();
        Mediator.Instance.LoadPlayerDeck(playersDeck);

        var peer = new ENetMultiplayerPeer();
        Error err = peer.CreateServer(PORT, 1); //Massimo 2 giocatori

        if (err != Error.Ok)
        {
            GD.PrintErr($"Server error: {err}");
            return;
        }

        Multiplayer.MultiplayerPeer = peer;
        GD.Print("Waiting for opponent...");
        DisableButtons();
    }

    private void OnJoinButtonPressed()
    {
        playersDeck = new();
        Mediator.Instance.LoadPlayerDeck(playersDeck);

        var peer = new ENetMultiplayerPeer();
        Error err = peer.CreateClient(IP_ADDRESS, PORT);

        if (err != Error.Ok)
        {
            GD.PrintErr($"Client error: {err}");
            return;
        }

        Multiplayer.MultiplayerPeer = peer;
        DisableButtons();
    }
    
    //Il server riceve il segnale 
    private void OnClientConnected(long id)
    {
        if (!Multiplayer.IsServer())
            return;
        
        //Chiama il metodo del client inviando il proprio mazzo serializzato
        RpcId(id, MethodName.RecieveServersDeckAndSendClients, Mediator.Instance.SerializeDeckAsJson(playersDeck));
    }


    //Chiamato solo dal server
    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RecieveServersDeckAndSendClients(string deckJson)
    {
        //Salva il mazzo del server
        opponentsDeck = new Deck();
        Mediator.Instance.DeserializeDeckFromJson(deckJson, opponentsDeck);

        //Risponde chiamando il metodo del server ed inviando il proprio mazzo serializzato
        RpcId(1, MethodName.ReceiveClientDeckAndStartGame, Mediator.Instance.SerializeDeckAsJson(playersDeck));
    }
    
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void ReceiveClientDeckAndStartGame(string deckJson)
    {
        if (!Multiplayer.IsServer())
            return;
        
        //Salva il mazzo del client
        opponentsDeck = new Deck();
        Mediator.Instance.DeserializeDeckFromJson(deckJson, opponentsDeck);

        Rpc(MethodName.StartMatch);
    }
    
    [Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = true,
        TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void StartMatch()
    {
        if (playersDeck == null || opponentsDeck == null)
            return;

        Mediator.Instance.SetMultiplayerScene(playersDeck, opponentsDeck);
    }
}
