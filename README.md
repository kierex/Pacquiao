# Champion Boxing - Multiplayer Boxing Game

A **legitimate, from-scratch multiplayer boxing game** built with **Godot 4.3 (C#)**. Exports to Android APK, iOS, Web, and Desktop.

## Features

- **Real-time multiplayer** via Godot's ENet (UDP) - direct IP connect
- **2-player boxing** with movement, light/heavy punches, blocking, dodging
- **Complete UI flow**: Main Menu → Lobby → Game → Results
- **Touch controls** optimized for mobile
- **Round-based matches** with health/stamina system
- **100% original code & assets** - no copyright issues

## Project Structure

```
pacquiao-game/
├── src/
│   ├── Network/          # NetworkManager, PlayerData (multiplayer)
│   ├── Gameplay/         # Player, Arena, GameMode (core gameplay)
│   ├── UI/               # MainMenu, Lobby, GameHUD, GameOver
│   └── Core/             # GameManager (state management)
├── scenes/               # .tscn scene files
├── assets/               # Placeholder art/sounds
├── .github/workflows/    # GitHub Actions CI/CD
├── export_presets.cfg    # Android export config
├── project.godot         # Project settings
├── ChampionBoxing.csproj # C# project
├── build.sh              # One-command APK build (local + cloud)
├── generate_keystore.sh  # Debug keystore generator
└── README.md             # This file
```

## 🚀 Get the APK WITHOUT Installing Anything (GitHub Actions)

**No Godot, no .NET, no Android SDK needed locally!**

1. **Create a GitHub repo** and push this project:
   ```bash
   git init && git add . && git commit -m "Champion Boxing"
   git remote add origin https://github.com/YOUR_USERNAME/ChampionBoxing.git
   git push -u origin main
   ```

2. **Trigger the build**:
   - Go to your repo on GitHub → **Actions** tab
   - Click **"Build Android APK"** workflow
   - Click **"Run workflow"** → **Run workflow**
   - Wait ~3-5 minutes

3. **Download the APK**:
   - Click the completed workflow run
   - Scroll to **Artifacts** → Download `ChampionBoxing-APK`
   - Extract ZIP → install `ChampionBoxing.apk` on your phone

---

## 🛠 Local Build (If You Have Tools Installed)

### Requirements
- **Godot 4.3+** (with .NET support)
- **.NET 8 SDK**
- **Android SDK** (API 34, NDK r26d, Build Tools 34.0.0)
- **Java 17+**

### Quick Start

```bash
cd pacquiao-game

# 1. Generate debug keystore (once)
./generate_keystore.sh

# 2. Build APK
./build.sh debug        # Debug build
./build.sh release      # Release build (needs release keystore)

# 3. Install on device
adb install -r builds/ChampionBoxing.apk
```

---

## 🎮 Multiplayer Setup

1. **Host**: Launch game → "HOST GAME" → share your local IP
2. **Join**: Launch game → "JOIN GAME" → enter host IP → "CONNECT"
3. **Play**: Host presses "START GAME" when both players in lobby

**Note**: Both devices must be on same network (LAN/WiFi) or use port forwarding/VPN for internet play.

---

## 🎮 Controls

### Keyboard (Desktop)
| Action | Key |
|--------|-----|
| Move | WASD / Arrow Keys |
| Light Punch | J |
| Heavy Punch | K |
| Block | L (hold) |
| Dodge | Space |
| Pause | Esc |

### Touch (Mobile)
- **Left side**: Virtual joystick for movement
- **Right side**: Block / Dodge buttons
- **Bottom right**: Jab / Cross punch buttons

---

## 🔧 Extending the Game

### Add New Characters
1. Create new Player.tscn variants with different stats
2. Modify `PlayerData.CharacterId` to select variant
3. Add character select UI in Lobby

### Add Game Modes
1. Extend `GameMode.cs` with new logic
2. Create new scene inheriting from Main.tscn
3. Add mode selection in MainMenu

### Add Online Matchmaking
1. Integrate **Nakama** (open-source game server)
2. Replace direct IP connect with matchmaking RPC
3. Add account system, leaderboards, etc.

### Improve Graphics
1. Replace placeholder shapes in Player.tscn with sprite sheets
2. Add particle effects for hits, dust, sweat
3. Create animated arena backgrounds

---

## ⚖️ Legal

- **Original IP** - "Champion Boxing" branding, no real person likeness
- **MIT License** - Use freely for commercial/non-commercial projects
- **No NetEase/Pacquiao assets** - Clean room implementation

---

## 🐛 Troubleshooting

| Issue | Solution |
|-------|----------|
| "Godot not found" | Use GitHub Actions build instead! |
| ".NET build fails" | Use GitHub Actions build instead! |
| "APK won't install" | Enable "Unknown sources" in Android settings |
| "Can't connect" | Check firewall, same network, correct IP |
| "Export fails" | Use GitHub Actions build instead! |

---

## 📋 Next Steps

- [ ] Add sprite animations (replace colored rectangles)
- [ ] Implement sound effects & music
- [ ] Add Nakama backend for internet matchmaking
- [ ] Create character customization
- [ ] Add tournament bracket mode
- [ ] Implement replay system
- [ ] Add gamepad support

---

**Built with Godot 4.3 + C#** — Your game, your IP, zero legal risk.