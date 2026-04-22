using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;

namespace PlumberQuest.Entities;

/// <summary>Visual-only coin that pops up out of a question block and fades.</summary>
public class CoinPopup : Entity
{
    private Texture2D? _coinTex;
    private Texture2D? _pixel;
    private float _life = 0.5f;
    private const float MaxLife = 0.5f;

    public CoinPopup(Vector2 position)
    {
        Position = position;
        Velocity = new Vector2(0, -180f);
    }

    public override AABB LocalBounds => new(0, 0, 10, 10);

    public override void LoadContent(ContentManager content)
    {
        try { _coinTex = content.Load<Texture2D>("Sprites/coin"); } catch { }
        try
        {
            _pixel = new Texture2D(Game1.Instance.GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.Yellow });
        }
        catch { }
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _life -= dt;
        Position.Y += Velocity.Y * dt;
        // Slow down and float
        Velocity.Y += 400f * dt;
        if (_life <= 0) IsAlive = false;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        float alpha = _life / MaxLife;
        if (_coinTex != null)
        {
            spriteBatch.Draw(_coinTex,
                new Rectangle((int)Position.X, (int)Position.Y, 12, 12),
                new Rectangle(0, 0, 16, 16),
                Color.White * alpha);
        }
        else if (_pixel != null)
        {
            spriteBatch.Draw(_pixel,
                new Rectangle((int)Position.X, (int)Position.Y, 10, 10),
                Color.Yellow * alpha);
        }
    }
}
