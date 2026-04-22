using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace PlumberQuest.Physics;

public class PhysicsWorld
{
    private const float Gravity        = 1400f;   // px/s²
    private const float FallMultiplier = 1.5f;    // extra gravity after apex
    private const float MaxFallSpeed   = 800f;

    private readonly List<AABB> _staticColliders = new();

    public void Clear() => _staticColliders.Clear();

    public void AddStaticCollider(AABB box) => _staticColliders.Add(box);

    /// <summary>Apply gravity and resolve collisions for a dynamic body.
    /// Returns the corrected position, velocity, and grounded status.</summary>
    public void Step(
        ref Vector2 position,
        ref Vector2 velocity,
        AABB bounds,            // bounds relative to position (offset)
        float dt,
        out bool grounded,
        out bool hitCeiling,
        out bool hitWallLeft,
        out bool hitWallRight)
    {
        grounded = hitCeiling = hitWallLeft = hitWallRight = false;

        // Apply gravity
        float grav = Gravity * (velocity.Y > 0 ? FallMultiplier : 1f);
        velocity.Y += grav * dt;
        if (velocity.Y > MaxFallSpeed) velocity.Y = MaxFallSpeed;

        // Resolve X then Y (axis-separated)
        position.X += velocity.X * dt;
        var boxX = new AABB(position.X + bounds.X, position.Y + bounds.Y, bounds.Width, bounds.Height);
        foreach (var s in _staticColliders)
        {
            if (!boxX.Intersects(s)) continue;
            if (velocity.X > 0) { position.X = s.Left - bounds.X - bounds.Width;  hitWallRight = true; }
            else if (velocity.X < 0) { position.X = s.Right - bounds.X;           hitWallLeft  = true; }
            velocity.X = 0;
            boxX = new AABB(position.X + bounds.X, position.Y + bounds.Y, bounds.Width, bounds.Height);
        }

        position.Y += velocity.Y * dt;
        var boxY = new AABB(position.X + bounds.X, position.Y + bounds.Y, bounds.Width, bounds.Height);
        foreach (var s in _staticColliders)
        {
            if (!boxY.Intersects(s)) continue;
            if (velocity.Y > 0) { position.Y = s.Top  - bounds.Y - bounds.Height; grounded    = true; }
            else if (velocity.Y < 0) { position.Y = s.Bottom - bounds.Y;          hitCeiling  = true; }
            velocity.Y = 0;
            boxY = new AABB(position.X + bounds.X, position.Y + bounds.Y, bounds.Width, bounds.Height);
        }
    }

    public AABB GetWorldAABB(Vector2 position, AABB localBounds) =>
        new(position.X + localBounds.X, position.Y + localBounds.Y, localBounds.Width, localBounds.Height);

    public IEnumerable<AABB> GetStaticColliders() => _staticColliders;
}
