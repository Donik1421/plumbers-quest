using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;
using PlumberQuest.Utils;
using System.Collections.Generic;

namespace PlumberQuest.Entities;

public enum EnemyType { Walker, Shell, Flyer }
public enum EnemyState { Patrol, Shell, ShellSliding, Dying, Dead }

public class Enemy : Entity
{
    private EnemyType _type;
    private EnemyState _state = EnemyState.Patrol;
    private float _speed;
    private float _dyingTimer;
    private float _sineTimer;
    private float _startY;

    private Texture2D? _texture;
    private Dictionary<string, Animation> _animations = new();
    private Animation? _currentAnim;

    public EnemyType Type => _type;
    public EnemyState State => _state;

    private const float WalkerSpeed = 60f;
    private const float FlyerSpeed  = 50f;
    private const float ShellSpeed  = 200f;

    public Enemy(EnemyType type, Vector2 position)
    {
        _type    = type;
        Position = position;
        _startY  = position.Y;
        _speed   = type == EnemyType.Flyer ? FlyerSpeed : WalkerSpeed;
        Velocity.X = -_speed;
    }

    public override AABB LocalBounds => new(-7, -14, 14, 14);

    public override void LoadContent(ContentManager content)
    {
        try
        {
            string asset = _type switch
            {
                EnemyType.Shell => "Sprites/shell_enemy",
                EnemyType.Flyer => "Sprites/flyer",
                _               => "Sprites/walker"
            };
            _texture = content.Load<Texture2D>(asset);
            BuildAnimations();
        }
        catch { }
    }

    private void BuildAnimations()
    {
        if (_texture == null) return;
        var ss = new Spritesheet(16, 16, _texture.Width / 16);
        _animations["walk"]   = ss.CreateAnimation(new[] { (0, 0), (1, 0) }, 0.15f);
        _animations["shell"]  = ss.CreateAnimation(new[] { (2, 0) }, 0.2f);
        _animations["dying"]  = ss.CreateAnimation(new[] { (3, 0) }, 0.2f, PlayMode.Once);
        SetAnimation("walk");
    }

    private void SetAnimation(string name)
    {
        if (_animations.TryGetValue(name, out var anim) && anim != _currentAnim)
        {
            anim.Reset();
            _currentAnim = anim;
        }
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        if (_state == EnemyState.Dead) return;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_state == EnemyState.Dying)
        {
            _dyingTimer -= dt;
            _currentAnim?.Update(dt);
            if (_dyingTimer <= 0) { _state = EnemyState.Dead; IsAlive = false; }
            return;
        }

        if (_type == EnemyType.Flyer)
        {
            _sineTimer += dt;
            Position.X += Velocity.X * dt;
            Position.Y = _startY + (float)System.Math.Sin(_sineTimer * 2f) * 20f;
            // Reverse on collision with walls (simplified)
            if (world.GetWorldAABB(Position, LocalBounds).Left < 0) Velocity.X = System.Math.Abs(Velocity.X);
        }
        else
        {
            world.Step(ref Position, ref Velocity, LocalBounds, dt,
                out bool grounded, out _, out bool hitLeft, out bool hitRight);

            if (hitLeft || hitRight)
            {
                Velocity.X = -Velocity.X;
                FacingRight = Velocity.X > 0;
            }

            if (_state == EnemyState.ShellSliding)
            {
                // Shell doesn't turn at edges; stops at walls
                if (hitLeft || hitRight) { _state = EnemyState.Shell; Velocity.X = 0; }
            }
            else if (_state == EnemyState.Patrol)
            {
                // Turn at ledges: check ahead
                var wb = world.GetWorldAABB(Position, LocalBounds);
                float checkX = FacingRight ? wb.Right + 2 : wb.Left - 2;
                var ledgeCheck = new AABB(checkX, wb.Bottom, 2, 4);
                bool ledgeAhead = true;
                foreach (var s in world.GetStaticColliders())
                    if (ledgeCheck.Intersects(s)) { ledgeAhead = false; break; }
                if (ledgeAhead) { Velocity.X = -Velocity.X; FacingRight = !FacingRight; }
            }
        }

        _currentAnim?.Update(dt);
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (_state == EnemyState.Shell || _state == EnemyState.ShellSliding)
            SetAnimation("shell");
        else
            SetAnimation("walk");
    }

    /// <summary>Player stomped this enemy from above.</summary>
    public void Stomp(Player player)
    {
        switch (_state)
        {
            case EnemyState.Patrol:
                if (_type == EnemyType.Shell)
                {
                    _state     = EnemyState.Shell;
                    Velocity.X = 0;
                    player.AddScore(100);
                }
                else
                {
                    StartDying();
                    player.AddScore(200);
                }
                break;
            case EnemyState.Shell:
                // Kick the shell
                _state     = EnemyState.ShellSliding;
                Velocity.X = player.FacingRight ? ShellSpeed : -ShellSpeed;
                FacingRight = Velocity.X > 0;
                player.AddScore(400);
                break;
            case EnemyState.ShellSliding:
                // Stop shell
                _state     = EnemyState.Shell;
                Velocity.X = 0;
                break;
        }
    }

    /// <summary>Hit by fireball.</summary>
    public void HitByFireball()
    {
        if (_state == EnemyState.Dying || _state == EnemyState.Dead) return;
        StartDying();
    }

    private void StartDying()
    {
        _state     = EnemyState.Dying;
        _dyingTimer = 0.5f;
        Velocity    = Vector2.Zero;
        SetAnimation("dying");
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null || _state == EnemyState.Dead) return;
        var src  = _currentAnim?.CurrentFrame ?? new Microsoft.Xna.Framework.Rectangle(0, 0, 16, 16);
        var dest = new Microsoft.Xna.Framework.Rectangle(
            (int)(Position.X - src.Width / 2f),
            (int)(Position.Y - src.Height),
            src.Width, src.Height);
        var effect = FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        spriteBatch.Draw(_texture, dest, src, Color.White, 0f, Vector2.Zero, effect, 0f);
    }
}
