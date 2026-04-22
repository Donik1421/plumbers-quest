using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;

namespace PlumberQuest.Entities;

public abstract class Entity
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool IsAlive = true;
    public bool FacingRight = true;

    /// <summary>Local bounds (offset from position, used for physics & collision).</summary>
    public abstract AABB LocalBounds { get; }

    public AABB WorldBounds => new(
        Position.X + LocalBounds.X,
        Position.Y + LocalBounds.Y,
        LocalBounds.Width,
        LocalBounds.Height);

    public virtual void LoadContent(ContentManager content) { }
    public abstract void Update(GameTime gameTime, PhysicsWorld world);
    public abstract void Draw(SpriteBatch spriteBatch);
}
