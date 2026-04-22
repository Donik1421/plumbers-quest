using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using PlumberQuest.Entities;
using PlumberQuest.Level;
using PlumberQuest.Physics;
using PlumberQuest.UI;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace PlumberQuest.Scenes;

public class LevelScene : Scene
{
    private readonly string _tmxAsset;
    private readonly string _worldName;

    private TiledMapLoader _map    = new();
    private PhysicsWorld   _world  = new();
    private Camera         _camera = null!;
    private HUD            _hud    = new();

    private Player _player = null!;
    private List<Entity> _entities = new();
    private List<Projectile> _projectiles = new();
    private List<Entity> _pendingSpawns = new();

    private Texture2D? _tileset;

    // Post-level state
    private float _transitionTimer;
    private bool _transitioning;
    private string? _nextLevel;

    public LevelScene(Game1 game, string tmxAsset, string worldName) : base(game)
    {
        _tmxAsset  = tmxAsset;
        _worldName = worldName;
    }

    public override void LoadContent(ContentManager content)
    {
        _camera = new Camera(Game1.InternalWidth, Game1.InternalHeight);
        _hud.LoadContent(content);

        try { _tileset = content.Load<Texture2D>("Sprites/tileset"); } catch { }

        // Load TMX if it exists
        string tmxPath = Path.Combine(content.RootDirectory, _tmxAsset + ".tmx");
        if (File.Exists(tmxPath))
        {
            _map.Load(tmxPath);
        }
        else
        {
            GenerateFallbackMap();
        }

        _world.Clear();
        _map.BuildColliders(_world);
        _camera.SetLevelWidth(_map.PixelWidth);

        // Spawn player
        var playerSpawn = _map.Spawns.FirstOrDefault(s => s.Type == "Player");
        Vector2 playerPos = playerSpawn?.Position ?? new Vector2(48, 300);
        _player = new Player(Game, playerPos);
        _player.LoadContent(content);
        _player.OnSpawnProjectile = p =>
        {
            p.LoadContent(content);
            _pendingSpawns.Add(p);
        };

        // Spawn entities
        foreach (var spawn in _map.Spawns)
        {
            Entity? entity = spawn.Type switch
            {
                "Walker" => new Enemy(EnemyType.Walker, spawn.Position),
                "Shell"  => new Enemy(EnemyType.Shell,  spawn.Position),
                "Flyer"  => new Enemy(EnemyType.Flyer,  spawn.Position),
                "Coin"   => new Coin(spawn.Position),
                "Mushroom"   => new PowerUpItem(spawn.Position, PowerUpState.Big),
                "FireFlower" => new PowerUpItem(spawn.Position, PowerUpState.Fire),
                _ => null
            };
            if (entity != null)
            {
                entity.LoadContent(content);
                _entities.Add(entity);
            }
        }

        // Blocks from map
        int questionIdx = 0;
        foreach (var block in _map.BuildBlocks())
        {
            block.LoadContent(content);

            // First ? block in each level gives a fire flower; rest give coins
            if (block.Type == BlockType.Question)
            {
                block.ContainsItem = questionIdx == 0 ? "fire" : null;
                questionIdx++;
            }

            block.OnCoinPopped = b =>
            {
                var popup = new CoinPopup(new Vector2(b.Position.X + 3, b.Position.Y - 14));
                popup.LoadContent(content);
                _entities.Add(popup);
            };

            block.OnActivated = b =>
            {
                string item = b.ContainsItem ?? "";
                PowerUpItem? pu = item switch
                {
                    "mushroom"   => new PowerUpItem(b.Position - new Vector2(0, 16), PowerUpState.Big),
                    "fire"       => new PowerUpItem(b.Position - new Vector2(0, 16), PowerUpState.Fire),
                    _ => null
                };
                if (pu != null)
                {
                    pu.LoadContent(content);
                    _entities.Add(pu);
                }
            };
            _entities.Add(block);
        }

        Game.AudioManager.PlayMusic(content, "Music/overworld");
    }

    private void GenerateFallbackMap()
    {
        // Build a simple flat map programmatically for testing when no TMX is present
        _map = new TiledMapLoader();
        // We'll directly add static colliders for the ground
        const int cols = 100, rows = 15;
        // Ground row
        for (int c = 0; c < cols; c++)
            _world.AddStaticCollider(new AABB(c * 16, (rows - 1) * 16, 16, 16));
        // Add a few platform rows
        for (int c = 5; c <= 9; c++)
            _world.AddStaticCollider(new AABB(c * 16, (rows - 4) * 16, 16, 16));

        _camera.SetLevelWidth(cols * 16);

        // Programmatic spawns
        _map.Spawns.AddRange(new[]
        {
            new EntitySpawn("Player",  new Vector2(32, 200)),
            new EntitySpawn("Walker",  new Vector2(160, 208)),
            new EntitySpawn("Coin",    new Vector2(96, 160)),
            new EntitySpawn("GoalPost",new Vector2(1500, 100))
        });
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_transitioning)
        {
            _transitionTimer -= dt;
            if (_transitionTimer <= 0)
            {
                if (_nextLevel != null)
                    Game.SceneManager.ReplaceScene(new LevelScene(Game, _nextLevel, GetNextWorldName(_nextLevel)));
                else
                    Game.SceneManager.ReplaceScene(new VictoryScene(Game));
            }
            return;
        }

        _player.Update(gameTime, _world);

        if (_player.IsDead)
        {
            _transitionTimer = 3f;
            _transitioning   = true;
            _nextLevel       = _player.Lives > 0 ? _tmxAsset : null;
            if (_player.Lives <= 0)
            {
                _transitionTimer = 2f;
                Game.SceneManager.ReplaceScene(new GameOverScene(Game, _player.Score));
            }
            return;
        }

        if (_player.IsVictory && !_transitioning)
        {
            _transitioning   = true;
            _transitionTimer = 3f;
            _nextLevel       = GetNextLevel(_tmxAsset);
        }

        // Update entities (snapshot to avoid mutation issues)
        var entitySnapshot = _entities.ToArray();
        foreach (var entity in entitySnapshot)
            entity.Update(gameTime, _world);
        var projSnapshot = _projectiles.ToArray();
        foreach (var proj in projSnapshot)
            proj.Update(gameTime, _world);

        // Collision: player vs entities
        ResolvePlayerEntityCollisions();

        // Flush spawns queued during collision resolution
        if (_pendingSpawns.Count > 0)
        {
            foreach (var e in _pendingSpawns)
            {
                if (e is Projectile proj) _projectiles.Add(proj);
                else _entities.Add(e);
            }
            _pendingSpawns.Clear();
        }

        // Remove dead entities
        _entities.RemoveAll(e => !e.IsAlive);
        _projectiles.RemoveAll(p => !p.IsAlive);

        _camera.Follow(_player.Position);
    }

    private void ResolvePlayerEntityCollisions()
    {
        var playerBounds = _player.WorldBounds;
        // Snapshot to safely iterate while callbacks may add to _pendingSpawns
        var snapshot = _entities.ToArray();
        foreach (var entity in snapshot)
        {
            if (!entity.IsAlive) continue;

            if (entity is Coin coin)
            {
                if (playerBounds.Intersects(coin.WorldBounds))
                    coin.Collect(_player);
                continue;
            }

            if (entity is PowerUpItem pu)
            {
                if (playerBounds.Intersects(pu.WorldBounds))
                    pu.Collect(_player);
                continue;
            }

            if (entity is Block block)
            {
                // Head-bump: physics zeroes Velocity.Y before we get here, so use HitCeiling flag
                if (_player.HitCeiling &&
                    playerBounds.Right > block.WorldBounds.Left &&
                    playerBounds.Left  < block.WorldBounds.Right &&
                    System.Math.Abs(playerBounds.Top - block.WorldBounds.Bottom) < 4f)
                {
                    block.Hit(_player);
                }
                continue;
            }

            if (entity is Enemy enemy)
            {
                if (!playerBounds.Intersects(enemy.WorldBounds)) continue;
                if (enemy.State == EnemyState.Dead || enemy.State == EnemyState.Dying) continue;

                // Stomp: player falling onto enemy
                bool stompable = _player.Velocity.Y > 0 &&
                                 playerBounds.Bottom < enemy.WorldBounds.Center.Y + 6;
                if (stompable)
                {
                    enemy.Stomp(_player);
                    _player.Velocity = new Vector2(_player.Velocity.X, -280f); // small bounce
                    Game.AudioManager.PlaySfx("stomp");
                }
                else
                {
                    _player.TakeDamage();
                }
            }
        }

        // Projectile vs enemy
        var projSnap   = _projectiles.ToArray();
        var entitySnap = _entities.ToArray();
        foreach (var proj in projSnap)
        {
            foreach (var entity in entitySnap)
            {
                if (entity is Enemy enemy && proj.IsAlive &&
                    proj.WorldBounds.Intersects(enemy.WorldBounds))
                {
                    enemy.HitByFireball();
                    proj.IsAlive = false;
                    _player.AddScore(200);
                    Game.AudioManager.PlaySfx("stomp");
                }
            }
        }

        // Goal post / flag detection
        foreach (var spawn in _map.Spawns)
        {
            if (spawn.Type == "GoalPost")
            {
                var goalBox = new AABB(spawn.Position.X - 8, 0, 16, _map.PixelHeight);
                if (playerBounds.Intersects(goalBox) && !_player.IsVictory)
                    _player.TriggerVictory();
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Apply camera transform
        spriteBatch.End();
        spriteBatch.Begin(
            Microsoft.Xna.Framework.Graphics.SpriteSortMode.Deferred,
            Microsoft.Xna.Framework.Graphics.BlendState.AlphaBlend,
            Microsoft.Xna.Framework.Graphics.SamplerState.PointClamp,
            null, null, null,
            Matrix.CreateTranslation(-(int)_camera.X, 0, 0));

        DrawTileLayer(_map.BackgroundLayer, spriteBatch);
        DrawTileLayer(_map.CollisionLayer,  spriteBatch);

        foreach (var entity in _entities) entity.Draw(spriteBatch);
        foreach (var proj in _projectiles) proj.Draw(spriteBatch);
        _player.Draw(spriteBatch);

        DrawTileLayer(_map.ForegroundLayer, spriteBatch);

        // Back to normal transform for HUD
        spriteBatch.End();
        spriteBatch.Begin(
            Microsoft.Xna.Framework.Graphics.SpriteSortMode.Deferred,
            Microsoft.Xna.Framework.Graphics.BlendState.AlphaBlend,
            Microsoft.Xna.Framework.Graphics.SamplerState.PointClamp);

        _hud.Draw(spriteBatch, _player, _worldName);
    }

    private void DrawTileLayer(int[]? layer, SpriteBatch sb)
    {
        if (layer == null || _tileset == null) return;
        int cols      = _map.MapWidthTiles;
        int tileSize  = TiledMapLoader.TileSize;
        int tsColumns = _tileset.Width / tileSize;

        var vis = _camera.VisibleBounds;
        int colStart = System.Math.Max(0, vis.Left / tileSize);
        int colEnd   = System.Math.Min(cols - 1, vis.Right / tileSize);
        int rowStart = System.Math.Max(0, vis.Top / tileSize);
        int rowEnd   = System.Math.Min(_map.MapHeightTiles - 1, vis.Bottom / tileSize);

        for (int row = rowStart; row <= rowEnd; row++)
        {
            for (int col = colStart; col <= colEnd; col++)
            {
                int idx = row * cols + col;
                if (idx >= layer.Length) continue;
                int gid = layer[idx];
                if (gid == 0) continue;

                int g   = gid - 1; // Tiled GIDs are 1-based
                int tc  = g % tsColumns;
                int tr  = g / tsColumns;
                var src = new Rectangle(tc * tileSize, tr * tileSize, tileSize, tileSize);
                var dst = new Rectangle(col * tileSize, row * tileSize, tileSize, tileSize);
                sb.Draw(_tileset, dst, src, Color.White);
            }
        }
    }

    private static string? GetNextLevel(string current) => current switch
    {
        "Levels/1-1" => "Levels/1-2",
        "Levels/1-2" => "Levels/1-3",
        _            => null
    };

    private static string GetNextWorldName(string asset) => asset switch
    {
        "Levels/1-2" => "WORLD 1-2",
        "Levels/1-3" => "WORLD 1-3",
        _            => "WORLD 1-1"
    };
}
