using Microsoft.Xna.Framework;

namespace PlumberQuest.Physics;

/// <summary>Axis-Aligned Bounding Box value type.</summary>
public struct AABB
{
    public float X;
    public float Y;
    public float Width;
    public float Height;

    public AABB(float x, float y, float width, float height)
    {
        X = x; Y = y; Width = width; Height = height;
    }

    public float Left   => X;
    public float Right  => X + Width;
    public float Top    => Y;
    public float Bottom => Y + Height;
    public Vector2 Center => new(X + Width / 2f, Y + Height / 2f);

    public bool Intersects(AABB other) =>
        Left < other.Right && Right > other.Left &&
        Top  < other.Bottom && Bottom > other.Top;

    public Rectangle ToRectangle() =>
        new((int)X, (int)Y, (int)Width, (int)Height);

    public static AABB FromCenter(float cx, float cy, float w, float h) =>
        new(cx - w / 2f, cy - h / 2f, w, h);
}
