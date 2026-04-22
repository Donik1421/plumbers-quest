using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;

namespace PlumberQuest.Entities;

/// <summary>Mushroom or Fire Flower power-up item.</summary>
public class PowerUpItem : Entity
{
    private Texture2D? _texture;
    private readonly PowerUpState _grantsState;
    private bool _collected;

    public PowerUpItem(Vector2 position, PowerUpState grants)
    {
        Position      = position;
        _grantsState  = grants;
        Velocity.X    = 40f;
    }

    public override AABB LocalBounds => new(-7, -14, 14, 14);

    public override void LoadContent(ContentManager content)
    {
        try
        {
            string asset = _grantsState == PowerUpState.Fire ? "Sprites/fire_flower" : "Sprites/mushroom";
            _texture = content.Load<Texture2D>(asset);
        }
        catch { }
    }

    public void Collect(Player player)
    {
        if (_collected) return;
        _collected = true;
        IsAlive    = false;
        player.ApplyPowerUp(_grantsState);
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        if (_grantsState == PowerUpState.Big)
        {
            // Mushroom moves and bounces
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            world.Step(ref Position, ref Velocity, LocalBounds, dt,
                out _, out _, out bool hitLeft, out bool hitRight);
            if (hitLeft || hitRight) Velocity.X = -Velocity.X;
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null || _collected) return;
        spriteBatch.Draw(_texture,
            new Microsoft.Xna.Framework.Rectangle(
                (int)(Position.X - 7), (int)(Position.Y - 14), 14, 14),
            Color.White);
    }
}
