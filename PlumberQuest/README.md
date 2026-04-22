# Plumber Quest

A 2D side-scrolling platformer game built with **MonoGame 3.8.2 / C# 12 (.NET 8)**, inspired by classic Super Mario Bros. gameplay.

## Project Structure

```
PlumberQuest/
├── Core/
│   ├── Scene.cs            # Abstract scene base class
│   ├── SceneManager.cs     # Stack-based scene manager (Push/Pop/Replace)
│   ├── InputManager.cs     # Keyboard + gamepad abstraction
│   └── AudioManager.cs     # Music & SFX wrapper
├── Physics/
│   ├── AABB.cs             # Axis-Aligned Bounding Box
│   └── PhysicsWorld.cs     # Gravity, step simulation, collision resolution
├── Entities/
│   ├── Entity.cs           # Abstract entity base
│   ├── Player.cs           # Player with power-up states, coyote time, jump buffer
│   ├── Enemy.cs            # Walker, Shell, Flyer enemies with FSM AI
│   ├── Coin.cs             # Collectible coin
│   ├── Block.cs            # Brick and question blocks
│   ├── Projectile.cs       # Fireball projectile
│   └── PowerUpItem.cs      # Mushroom and fire flower
├── Scenes/
│   ├── TitleScene.cs       # Main menu
│   ├── LevelScene.cs       # Gameplay scene — loads TMX, runs game loop
│   ├── PauseScene.cs       # Pause overlay
│   ├── GameOverScene.cs    # Game over screen
│   └── VictoryScene.cs     # Victory / credits screen
├── Level/
│   ├── Camera.cs           # Side-scrolling camera with dead-zone
│   └── TiledMapLoader.cs   # Lightweight .tmx parser (CSV encoding)
├── UI/
│   ├── HUD.cs              # In-game HUD (score, coins, timer, lives)
│   └── Menu.cs             # Reusable menu widget
├── Utils/
│   ├── Animation.cs        # Frame animation (loop / once / ping-pong)
│   ├── Spritesheet.cs      # Spritesheet tile slicer
│   └── GameTimer.cs        # General-purpose countdown timer
└── Content/
    ├── Content.mgcb        # MGCB content project
    ├── Fonts/
    │   └── pixel.spritefont
    └── Levels/
        ├── 1-1.tmx
        ├── 1-2.tmx
        └── 1-3.tmx
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [MonoGame 3.8.2](https://monogame.net/articles/getting_started/index.html) with DesktopGL
- [MGCB Editor](https://docs.monogame.net/articles/tools/mgcb_editor.html) (for editing content pipeline)
- Windows 10/11 64-bit

## Getting Started

### 1. Install MonoGame templates (first time only)
```bash
dotnet new install MonoGame.Templates.CSharp
```

### 2. Restore dependencies
```bash
dotnet restore PlumberQuest/PlumberQuest.csproj
```

### 3. Add art & audio assets

The game code is complete but requires **original / CC0-licensed art and audio** assets in the `Content/` folder:

| Path | Description |
|---|---|
| `Sprites/tileset.png` | 16×16 tile atlas (ground, pipes, etc.) |
| `Sprites/player.png` | Player spritesheet (rows: small, big, fire) |
| `Sprites/walker.png` | Walker enemy spritesheet |
| `Sprites/shell_enemy.png` | Shell enemy spritesheet |
| `Sprites/flyer.png` | Flyer enemy spritesheet |
| `Sprites/coin.png` | 4-frame spinning coin |
| `Sprites/blocks.png` | Brick, question, used block tiles |
| `Sprites/fireball.png` | Fireball projectile sprite |
| `Sprites/mushroom.png` | Mushroom power-up sprite |
| `Sprites/fire_flower.png` | Fire flower power-up sprite |
| `Backgrounds/title.png` | Title screen background |
| `Music/title.mp3` | Title screen music |
| `Music/overworld.mp3` | Overworld level music |
| `Music/gameover.mp3` | Game over music |
| `Music/victory.mp3` | Victory music |

> **Tip:** Free CC0 assets can be found on [OpenGameArt.org](https://opengameart.org) and [itch.io](https://itch.io/game-assets/free).

### 4. Build the content
```bash
dotnet mgcb-editor PlumberQuest/Content/Content.mgcb
```
or use the MGCB Editor GUI to build all assets.

### 5. Run
```bash
dotnet run --project PlumberQuest/PlumberQuest.csproj
```

### 6. Build release (Windows x64)
```bash
dotnet publish PlumberQuest/PlumberQuest.csproj -c Release -r win-x64 --self-contained true -o publish/
```

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move Left/Right | Arrow Keys | D-Pad / Left Stick |
| Jump | Z | A |
| Run / Fire | X | B |
| Crouch | Down Arrow | D-Pad Down |
| Pause | Escape | Start |
| Confirm | Enter | A |

## Gameplay

- **Small Mario** → collect mushroom → **Big Mario** → collect fire flower → **Fire Mario**
- Taking damage cascades down: Fire → Big → Small → Death
- Stomp enemies from above to defeat them; Shell enemies can be kicked as projectiles
- Collect 100 coins to gain an extra life
- Reach the **Goal Post** at the end of each level to advance
- 3 levels: World 1-1, 1-2, and 1-3

## Architecture Overview

```
Game1 (MonoGame)
 └── SceneManager (stack-based)
      ├── TitleScene
      ├── LevelScene
      │    ├── PhysicsWorld (AABB collision resolution)
      │    ├── Player (coyote time, jump buffer, power-up FSM)
      │    ├── Enemy[] (patrol/chase/stun FSM)
      │    ├── Coin[], Block[], PowerUpItem[]
      │    ├── Projectile[]
      │    ├── TiledMapLoader (.tmx → static colliders + spawns)
      │    ├── Camera (dead-zone follow, level clamping)
      │    └── HUD
      ├── PauseScene (overlay)
      ├── GameOverScene
      └── VictoryScene
```

## License

Game source code: MIT License.
All bundled assets must be original, CC0, or properly licensed. No copyrighted Nintendo assets.
