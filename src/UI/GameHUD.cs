using Godot;
using ChampionBoxing.Gameplay;
using ChampionBoxing.Network;

namespace ChampionBoxing.UI;

public partial class GameHUD : CanvasLayer
{
    private GameMode _gameMode;
    private NetworkManager _networkManager;

    private ProgressBar _player1HealthBar;
    private ProgressBar _player1StaminaBar;
    private Label _player1Name;
    private ProgressBar _player2HealthBar;
    private ProgressBar _player2StaminaBar;
    private Label _player2Name;
    private Label _timerLabel;
    private Label _roundLabel;

    private TouchScreenButton _moveStick;
    private TouchScreenButton _blockButton;
    private TouchScreenButton _dodgeButton;
    private TouchScreenButton _lightPunchButton;
    private TouchScreenButton _heavyPunchButton;
    private Button _pauseButton;

    private VBoxContainer _pauseMenu;
    private Button _resumeButton;
    private Button _quitButton;

    private Vector2 _stickCenter;
    private bool _stickActive = false;
    private int _stickTouchId = -1;

    public override void _Ready()
    {
        _gameMode = GetNode<GameMode>("/root/GameMode");
        _networkManager = GetNode<NetworkManager>("/root/NetworkManager");

        _player1HealthBar = GetNode<ProgressBar>("TopBar/Player1Panel/Player1HealthBG/Player1HealthBar");
        _player1StaminaBar = GetNode<ProgressBar>("TopBar/Player1Panel/Player1HealthBG/Player1StaminaBar");
        _player1Name = GetNode<Label>("TopBar/Player1Panel/Player1Name");
        _player2HealthBar = GetNode<ProgressBar>("TopBar/Player2Panel/Player2HealthBG/Player2HealthBar");
        _player2StaminaBar = GetNode<ProgressBar>("TopBar/Player2Panel/Player2HealthBG/Player2StaminaBar");
        _player2Name = GetNode<Label>("TopBar/Player2Panel/Player2Name");
        _timerLabel = GetNode<Label>("TopBar/TimerLabel");
        _roundLabel = GetNode<Label>("TopBar/RoundLabel");

        _moveStick = GetNode<TouchScreenButton>("BottomControls/LeftControls/MoveStick");
        _blockButton = GetNode<TouchScreenButton>("BottomControls/RightControls/ActionButtons/BlockButton");
        _dodgeButton = GetNode<TouchScreenButton>("BottomControls/RightControls/ActionButtons/DodgeButton");
        _lightPunchButton = GetNode<TouchScreenButton>("BottomControls/RightControls/PunchButtons/LightPunchButton");
        _heavyPunchButton = GetNode<TouchScreenButton>("BottomControls/RightControls/PunchButtons/HeavyPunchButton");
        _pauseButton = GetNode<Button>("PauseButton");

        _pauseMenu = GetNode<VBoxContainer>("PauseMenu");
        _resumeButton = GetNode<Button>("PauseMenu/ResumeButton");
        _quitButton = GetNode<Button>("PauseMenu/QuitButton");

        _pauseButton.Pressed += OnPausePressed;
        _resumeButton.Pressed += OnResumePressed;
        _quitButton.Pressed += OnQuitPressed;

        _blockButton.Pressed += () => Input.ActionPress("block");
        _blockButton.Released += () => Input.ActionRelease("block");
        _dodgeButton.Pressed += () => Input.ActionPress("dodge");
        _lightPunchButton.Pressed += () => Input.ActionPress("punch_light");
        _heavyPunchButton.Pressed += () => Input.ActionPress("punch_heavy");

        _moveStick.GuiInput += OnStickInput;

        _gameMode.TimerUpdated += OnTimerUpdated;
        _gameMode.RoundStarted += OnRoundStarted;
        _gameMode.RoundEnded += OnRoundEnded;
        _gameMode.GameEnded += OnGameEnded;

        UpdatePlayerNames();
    }

    public override void _Process(double delta)
    {
        UpdateHealthBars();
    }

    private void UpdatePlayerNames()
    {
        var players = _networkManager.Players;
        int index = 0;
        foreach (var kvp in players)
        {
            if (index == 0)
            {
                _player1Name.Text = kvp.Value.Name;
            }
            else if (index == 1)
            {
                _player2Name.Text = kvp.Value.Name;
            }
            index++;
        }
    }

    private void UpdateHealthBars()
    {
        var localPlayer = GetLocalPlayer();
        var remotePlayer = GetRemotePlayer();

        if (localPlayer != null)
        {
            _player1HealthBar.Value = localPlayer.Data.Health;
            _player1StaminaBar.Value = localPlayer.Data.Stamina;
        }

        if (remotePlayer != null)
        {
            _player2HealthBar.Value = remotePlayer.Data.Health;
            _player2StaminaBar.Value = remotePlayer.Data.Stamina;
        }
    }

    private Player GetLocalPlayer()
    {
        var localPeerId = _networkManager.LocalPeerId;
        return GetNodeOrNull<Player>($"../Player_{localPeerId}");
    }

    private Player GetRemotePlayer()
    {
        foreach (var kvp in _networkManager.Players)
        {
            if (kvp.Key != _networkManager.LocalPeerId)
            {
                return GetNodeOrNull<Player>($"../Player_{kvp.Key}");
            }
        }
        return null;
    }

    private void OnStickInput(InputEvent @event)
    {
        if (@event is InputEventScreenTouch touch)
        {
            if (touch.Pressed)
            {
                _stickActive = true;
                _stickTouchId = touch.Index;
                _stickCenter = touch.Position;
                Input.ActionPress("move_right"); // Will be overridden by vector
            }
            else if (touch.Index == _stickTouchId)
            {
                _stickActive = false;
                _stickTouchId = -1;
                Input.ActionRelease("move_left");
                Input.ActionRelease("move_right");
                Input.ActionRelease("move_up");
                Input.ActionRelease("move_down");
            }
        }
        else if (@event is InputEventScreenDrag drag && drag.Index == _stickTouchId && _stickActive)
        {
            var delta = drag.Position - _stickCenter;
            var deadzone = 20f;

            Input.ActionRelease("move_left");
            Input.ActionRelease("move_right");
            Input.ActionRelease("move_up");
            Input.ActionRelease("move_down");

            if (Mathf.Abs(delta.X) > deadzone)
            {
                if (delta.X > 0) Input.ActionPress("move_right");
                else Input.ActionPress("move_left");
            }
            if (Mathf.Abs(delta.Y) > deadzone)
            {
                if (delta.Y < 0) Input.ActionPress("move_up");
                else Input.ActionPress("move_down");
            }
        }
    }

    private void OnTimerUpdated(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        _timerLabel.Text = $"{minutes}:{seconds:D2}";
    }

    private void OnRoundStarted(int round)
    {
        _roundLabel.Text = $"ROUND {round} / 3";
    }

    private void OnRoundEnded(int round, string winner)
    {
        _timerLabel.Text = $"ROUND {round} - {winner} WINS!";
    }

    private void OnGameEnded(string winner)
    {
        _timerLabel.Text = $"{winner} WINS THE MATCH!";
        GetTree().CreateTimer(3.0).Timeout += () =>
        {
            GetTree().ChangeSceneToFile("res://scenes/GameOver.tscn");
        };
    }

    private void OnPausePressed()
    {
        _pauseMenu.Visible = true;
        GetTree().Paused = true;
    }

    private void OnResumePressed()
    {
        _pauseMenu.Visible = false;
        GetTree().Paused = false;
    }

    private void OnQuitPressed()
    {
        GetTree().Paused = false;
        var gameManager = GetNode<GameManager>("/root/GameManager");
        gameManager.ReturnToMenu();
    }
}