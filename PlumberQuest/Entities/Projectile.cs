using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;

namespace PlumberQuest.Entities;

public class Projectile : Entity
{
    private const float Speed  = 250f;
    private const float Bounce = -200f;
    private Texture2D? _texture;

    public Projectile(Vector2 position, bool facingRight)
    {
        Position    = position;
        FacingRight = facingRight;
        Velocity.X  = facingRight ? Speed : -Speed;
        Velocity.Y  = -100f;
    }

    public override AABB LocalBounds => new(-4, -4, 8, 8);

    public override void LoadContent(ContentManager content)
    {
        try { _texture = content.Load<Texture2D>("Sprites/fireball"); } catch { }
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        world.Step(ref Position, ref Velocity, LocalBounds, dt,
            out bool grounded, out _, out bool hitLeft, out bool hitRight);

        if (grounded) Velocity.Y = Bounce;    // bounce off floor
        if (hitLeft || hitRight) IsAlive = false;   // destroy on wall

        if (Position.Y > 1500 || Position.X < -100 || Position.X > 10000) IsAlive = false;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null) return;
        spriteBatch.Draw(_texture,
            new Microsoft.Xna.Framework.Rectangle((int)Position.X - 4, (int)Position.Y - 4, 8, 8),
            Color.White);
    }
}
