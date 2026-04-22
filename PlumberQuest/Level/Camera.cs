using Microsoft.Xna.Framework;

namespace PlumberQuest.Level;

public class Camera
{
    private float _x;
    private const float DeadZoneLeft  = 0.3f; // 30% from left
    private const float DeadZoneRight = 0.5f; // 50% from left

    private int _levelWidth;
    private int _viewWidth;
    private int _viewHeight;

    public Camera(int viewWidth, int viewHeight)
    {
        _viewWidth  = viewWidth;
        _viewHeight = viewHeight;
    }

    public void SetLevelWidth(int pixels) => _levelWidth = pixels;

    public float X => _x;
    public float Y => 0; // vertical camera is fixed

    public Matrix Transform => Matrix.CreateTranslation(-_x, 0, 0);

    public void Follow(Vector2 target)
    {
        float deadLeft  = _x + _viewWidth * DeadZoneLeft;
        float deadRight = _x + _viewWidth * DeadZoneRight;

        if (target.X > deadRight)
            _x += target.X - deadRight;
        else if (target.X < deadLeft)
            _x -= deadLeft - target.X;

        // Clamp to level bounds
        _x = MathHelper.Clamp(_x, 0, System.Math.Max(0, _levelWidth - _viewWidth));
    }

    public Rectangle VisibleBounds => new((int)_x, 0, _viewWidth, _viewHeight);

    public Vector2 WorldToScreen(Vector2 world) => new(world.X - _x, world.Y - Y);
}
