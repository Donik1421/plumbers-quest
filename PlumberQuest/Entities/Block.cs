using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;
using PlumberQuest.Utils;

namespace PlumberQuest.Entities;

public enum BlockType { Brick, Question, Used, Solid }

public class Block : Entity
{
    public BlockType Type { get; private set; }
    private Texture2D? _texture;
    private Animation? _questionAnim;
    private bool _bumping;
    private float _bumpTimer;
    private float _bumpOrigY;
    private const float BumpHeight = 6f;
    private const float BumpDuration = 0.15f;

    // What to spawn when hit (null = coin, "mushroom", "fire")
    public string? ContainsItem { get; set; } = null;
    public System.Action<Block>? OnActivated;
    public System.Action<Block>? OnCoinPopped;

    public Block(BlockType type, Vector2 position)
    {
        Type     = type;
        Position = position;
    }

    public override AABB LocalBounds => new(0, 0, 16, 16);

    public override void LoadContent(ContentManager content)
    {
        try
        {
            _texture = content.Load<Texture2D>("Sprites/blocks");
            var ss   = new Spritesheet(16, 16, _texture.Width / 16);
            _questionAnim = ss.CreateAnimation(new[] { (0, 1), (1, 1), (2, 1) }, 0.2f);
        }
        catch { }
    }

    public void Hit(Player player)
    {
        if (Type == BlockType.Used || Type == BlockType.Solid) return;

        if (Type == BlockType.Brick && player.PowerUp != PowerUpState.Small)
        {
            IsAlive = false;
            player.AddScore(50);
            Game1.Instance.AudioManager.PlaySfx("blockbreak");
            return;
        }

        if (Type == BlockType.Question)
        {
            Type = BlockType.Used;
            OnActivated?.Invoke(this);
            Bump();
            if (ContainsItem == null) { player.CollectCoin(); OnCoinPopped?.Invoke(this); }
            Game1.Instance.AudioManager.PlaySfx("blockbump");
        }
        else
        {
            Bump();
            Game1.Instance.AudioManager.PlaySfx("blockbump");
        }
    }

    private void Bump()
    {
        _bumping   = true;
        _bumpTimer = 0;
        _bumpOrigY = Position.Y;
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        _questionAnim?.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        if (_bumping)
        {
            _bumpTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            float t = _bumpTimer / BumpDuration;
            float offset = -(float)System.Math.Sin(t * System.Math.PI) * BumpHeight;
            Position.Y = _bumpOrigY + offset;
            if (_bumpTimer >= BumpDuration) { _bumping = false; Position.Y = _bumpOrigY; }
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null) return;

        Microsoft.Xna.Framework.Rectangle src = Type switch
        {
            BlockType.Question => _questionAnim?.CurrentFrame ?? new(0, 16, 16, 16),
            BlockType.Used     => new Microsoft.Xna.Framework.Rectangle(48, 16, 16, 16),
            BlockType.Brick    => new Microsoft.Xna.Framework.Rectangle(0, 0, 16, 16),
            _                  => new Microsoft.Xna.Framework.Rectangle(16, 0, 16, 16)
        };

        spriteBatch.Draw(_texture,
            new Microsoft.Xna.Framework.Rectangle((int)Position.X, (int)Position.Y, 16, 16),
            src, Color.White);
    }
}
