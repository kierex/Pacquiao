using Godot;
using ChampionBoxing.Core;
using ChampionBoxing.Network;

namespace ChampionBoxing.UI;

public partial class GameOver : Control
{
    private GameManager _gameManager;
    private NetworkManager _networkManager;

    private Label _resultLabel;
    private Label _winnerLabel;
    private Label _player1StatName;
    private Label _player1StatScore;
    private Label _player1StatRounds;
    private Label _player2StatName;
    private Label _player2StatScore;
    private Label _player2StatRounds;
    private Button _rematchButton;
    private Button _mainMenuButton;

    public override void _Ready()
    {
        _gameManager = GetNode<GameManager>("/root/GameManager");
        _networkManager = GetNode<NetworkManager>("/root/NetworkManager");

        _resultLabel = GetNode<Label>("VBoxContainer/ResultLabel");
        _winnerLabel = GetNode<Label>("VBoxContainer/WinnerLabel");
        _player1StatName = GetNode<Label>("VBoxContainer/StatsContainer/Player1Stats/Player1StatName");
        _player1StatScore = GetNode<Label>("VBoxContainer/StatsContainer/Player1Stats/Player1StatScore");
        _player1StatRounds = GetNode<Label>("VBoxContainer/StatsContainer/Player1Stats/Player1StatRounds");
        _player2StatName = GetNode<Label>("VBoxContainer/StatsContainer/Player2Stats/Player2StatName");
        _player2StatScore = GetNode<Label>("VBoxContainer/StatsContainer/Player2Stats/Player2StatScore");
        _player2StatRounds = GetNode<Label>("VBoxContainer/StatsContainer/Player2Stats/Player2StatRounds");
        _rematchButton = GetNode<Button>("VBoxContainer/RematchButton");
        _mainMenuButton = GetNode<Button>("VBoxContainer/MainMenuButton");

        _rematchButton.Pressed += OnRematchPressed;
        _mainMenuButton.Pressed += OnMainMenuPressed;

        PopulateStats();
    }

    public void SetResult(string winner, bool isLocalPlayerWinner)
    {
        if (isLocalPlayerWinner)
        {
            _resultLabel.Text = "VICTORY!";
            _resultLabel.AddThemeColorOverride("font_color", new Color(0.2f, 1f, 0.2f));
        }
        else
        {
            _resultLabel.Text = "DEFEAT";
            _resultLabel.AddThemeColorOverride("font_color", new Color(1f, 0.3f, 0.3f));
        }
        _winnerLabel.Text = $"{winner} Wins!";
    }

    private void PopulateStats()
    {
        var players = _networkManager.Players;
        int index = 0;

        foreach (var kvp in players)
        {
            var data = kvp.Value;
            if (index == 0)
            {
                _player1StatName.Text = data.Name;
                _player1StatScore.Text = $"Score: {data.Score}";
                _player1StatRounds.Text = $"Rounds Won: {data.RoundWins}";
            }
            else if (index == 1)
            {
                _player2StatName.Text = data.Name;
                _player2StatScore.Text = $"Score: {data.Score}";
                _player2StatRounds.Text = $"Rounds Won: {data.RoundWins}";
            }
            index++;
        }
    }

    private void OnRematchPressed()
    {
        if (_networkManager.Role == NetworkManager.GameRole.Host)
        {
            _gameManager.StartGame();
        }
        else
        {
            // Client requests rematch - could send RPC to host
            GD.Print("Rematch requested");
        }
    }

    private void OnMainMenuPressed()
    {
        _gameManager.ReturnToMenu();
    }
}