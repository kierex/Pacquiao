using Godot;
using System;
using System.Collections.Generic;

namespace ChampionBoxing.Network;

public partial class NetworkManager : Node
{
    public enum ConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Hosting,
        Error
    }

    public enum GameRole
    {
        None,
        Host,
        Client
    }

    [Signal]
    public delegate void ConnectionStateChangedEventHandler(ConnectionState state);

    [Signal]
    public delegate void PeerConnectedEventHandler(long peerId);

    [Signal]
    public delegate void PeerDisconnectedEventHandler(long peerId);

    [Signal]
    public delegate void PlayerDataReceivedEventHandler(long peerId, PlayerData data);

    [Signal]
    public delegate void GameStartEventHandler();

    [Signal]
    public delegate void GameEndEventHandler(string winnerId);

    private ENetMultiplayerPeer _peer = new();
    private ConnectionState _state = ConnectionState.Disconnected;
    private GameRole _role = GameRole.None;
    private readonly Dictionary<long, PlayerData> _players = new();
    private long _localPeerId = -1;

    public ConnectionState State => _state;
    public GameRole Role => _role;
    public long LocalPeerId => _localPeerId;
    public IReadOnlyDictionary<long, PlayerData> Players => _players;

    public override void _Ready()
    {
        Multiplayer.PeerConnected += OnPeerConnected;
        Multiplayer.PeerDisconnected += OnPeerDisconnected;
        Multiplayer.ConnectedToServer += OnConnectedToServer;
        Multiplayer.ConnectionFailed += OnConnectionFailed;
        Multiplayer.ServerDisconnected += OnServerDisconnected;
    }

    public override void _ExitTree()
    {
        Multiplayer.PeerConnected -= OnPeerConnected;
        Multiplayer.PeerDisconnected -= OnPeerDisconnected;
        Multiplayer.ConnectedToServer -= OnConnectedToServer;
        Multiplayer.ConnectionFailed -= OnConnectionFailed;
        Multiplayer.ServerDisconnected -= OnServerDisconnected;
        Disconnect();
    }

    public async void HostGame(int port = 7777, int maxPlayers = 2)
    {
        if (_state != ConnectionState.Disconnected) return;

        SetState(ConnectionState.Hosting);
        _role = GameRole.Host;

        var error = _peer.CreateServer(port, maxPlayers);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create server: {error}");
            SetState(ConnectionState.Error);
            return;
        }

        Multiplayer.MultiplayerPeer = _peer;
        _localPeerId = 1; // Host is always peer ID 1
        _players[_localPeerId] = new PlayerData { PeerId = _localPeerId, Name = "Host" };

        SetState(ConnectionState.Connected);
        GD.Print($"Hosting game on port {port}");
    }

    public async void JoinGame(string ip, int port = 7777)
    {
        if (_state != ConnectionState.Disconnected) return;

        SetState(ConnectionState.Connecting);
        _role = GameRole.Client;

        var error = _peer.CreateClient(ip, port);
        if (error != Error.Ok)
        {
            GD.PrintErr($"Failed to create client: {error}");
            SetState(ConnectionState.Error);
            return;
        }

        Multiplayer.MultiplayerPeer = _peer;
        GD.Print($"Connecting to {ip}:{port}...");
    }

    public void Disconnect()
    {
        if (_state == ConnectionState.Disconnected) return;

        Multiplayer.MultiplayerPeer = null;
        _peer.Close();
        _players.Clear();
        _localPeerId = -1;
        _role = GameRole.None;
        SetState(ConnectionState.Disconnected);
        GD.Print("Disconnected");
    }

    public void SendPlayerData(PlayerData data)
    {
        if (_state != ConnectionState.Connected) return;

        RpcId(1, nameof(ReceivePlayerData), _localPeerId, data.ToDictionary());
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Unreliable)]
    private void ReceivePlayerData(long senderId, Godot.Collections.Dictionary data)
    {
        if (!_players.ContainsKey(senderId))
            _players[senderId] = new PlayerData();

        _players[senderId].FromDictionary(data);
        EmitSignal(SignalName.PlayerDataReceived, senderId, _players[senderId]);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void RequestStartGame()
    {
        if (_role != GameRole.Host) return;

        foreach (var peerId in _players.Keys)
        {
            if (peerId != 1)
                RpcId(peerId, nameof(StartGame));
        }
        StartGame();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void StartGame()
    {
        EmitSignal(SignalName.GameStart);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    public void EndGame(string winnerId)
    {
        EmitSignal(SignalName.GameEnd, winnerId);
    }

    private void OnPeerConnected(long peerId)
    {
        GD.Print($"Peer connected: {peerId}");
        if (_role == GameRole.Host)
        {
            _players[peerId] = new PlayerData { PeerId = peerId, Name = $"Player{peerId}" };
            // Send current players to new peer
            foreach (var kvp in _players)
            {
                if (kvp.Key != peerId)
                    RpcId(peerId, nameof(ReceivePlayerData), kvp.Key, kvp.Value.ToDictionary());
            }
        }
        EmitSignal(SignalName.PeerConnected, peerId);
    }

    private void OnPeerDisconnected(long peerId)
    {
        GD.Print($"Peer disconnected: {peerId}");
        _players.Remove(peerId);
        EmitSignal(SignalName.PeerDisconnected, peerId);
    }

    private void OnConnectedToServer()
    {
        GD.Print("Connected to server");
        _localPeerId = Multiplayer.GetUniqueId();
        _players[_localPeerId] = new PlayerData { PeerId = _localPeerId, Name = "Client" };
        SetState(ConnectionState.Connected);
    }

    private void OnConnectionFailed()
    {
        GD.PrintErr("Connection failed");
        SetState(ConnectionState.Error);
    }

    private void OnServerDisconnected()
    {
        GD.Print("Server disconnected");
        Disconnect();
    }

    private void SetState(ConnectionState newState)
    {
        _state = newState;
        EmitSignal(SignalName.ConnectionStateChanged, (int)newState);
    }
}