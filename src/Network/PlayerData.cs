using Godot;
using System;

namespace ChampionBoxing.Network;

[Serializable]
public partial class PlayerData : RefCounted
{
    public long PeerId { get; set; } = -1;
    public string Name { get; set; } = "Player";
    public int CharacterId { get; set; } = 0;
    public Vector2 Position { get; set; } = Vector2.Zero;
    public Vector2 Velocity { get; set; } = Vector2.Zero;
    public float Health { get; set; } = 100f;
    public float MaxHealth { get; set; } = 100f;
    public float Stamina { get; set; } = 100f;
    public float MaxStamina { get; set; } = 100f;
    public bool IsBlocking { get; set; } = false;
    public bool IsDodging { get; set; } = false;
    public int CurrentAction { get; set; } = 0; // 0=idle, 1=light, 2=heavy, 3=block, 4=dodge
    public int FacingDirection { get; set; } = 1; // 1=right, -1=left
    public int Score { get; set; } = 0;
    public int RoundWins { get; set; } = 0;

    public Godot.Collections.Dictionary ToDictionary()
    {
        return new Godot.Collections.Dictionary
        {
            { "PeerId", PeerId },
            { "Name", Name },
            { "CharacterId", CharacterId },
            { "Position", Position },
            { "Velocity", Velocity },
            { "Health", Health },
            { "MaxHealth", MaxHealth },
            { "Stamina", Stamina },
            { "MaxStamina", MaxStamina },
            { "IsBlocking", IsBlocking },
            { "IsDodging", IsDodging },
            { "CurrentAction", CurrentAction },
            { "FacingDirection", FacingDirection },
            { "Score", Score },
            { "RoundWins", RoundWins }
        };
    }

    public void FromDictionary(Godot.Collections.Dictionary dict)
    {
        PeerId = (long)dict.Get("PeerId", PeerId);
        Name = (string)dict.Get("Name", Name);
        CharacterId = (int)dict.Get("CharacterId", CharacterId);
        Position = (Vector2)dict.Get("Position", Position);
        Velocity = (Vector2)dict.Get("Velocity", Velocity);
        Health = (float)dict.Get("Health", Health);
        MaxHealth = (float)dict.Get("MaxHealth", MaxHealth);
        Stamina = (float)dict.Get("Stamina", Stamina);
        MaxStamina = (float)dict.Get("MaxStamina", MaxStamina);
        IsBlocking = (bool)dict.Get("IsBlocking", IsBlocking);
        IsDodging = (bool)dict.Get("IsDodging", IsDodging);
        CurrentAction = (int)dict.Get("CurrentAction", CurrentAction);
        FacingDirection = (int)dict.Get("FacingDirection", FacingDirection);
        Score = (int)dict.Get("Score", Score);
        RoundWins = (int)dict.Get("RoundWins", RoundWins);
    }

    public PlayerData Clone()
    {
        var clone = new PlayerData();
        clone.FromDictionary(ToDictionary());
        return clone;
    }
}