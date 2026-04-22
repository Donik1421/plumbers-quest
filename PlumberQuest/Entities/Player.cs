using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using PlumberQuest.Physics;
using PlumberQuest.Utils;
using System.Collections.Generic;

namespace PlumberQuest.Entities;

public enum PlayerState { Idle, Walk, Run, Jump, Fall, Crouch, Hurt, Dead, Victory }
public enum PowerUpState { Small, Big, Fire }

public class Player : Entity
{
    // Movement constants
    private const float WalkSpeed     = 150f;
    private const float RunSpeed      = 240f;
    private const float Acceleration  = 900f;
    private const float Deceleration  = 700f;
    private const float JumpForce     = -520f;
    private const float CoyoteTime    = 0.1f;
    private const float JumpBuffer    = 0.1f;

    // Tile size (16×16 px at 3× scale → 48 px on screen but internal 16px)
    private const int SmallW = 12, SmallH = 16;
    private const int BigW   = 12, BigH   = 26;

    private PlayerState _state    = PlayerState.Idle;
    private PowerUpState _powerUp = PowerUpState.Small;

    private bool _grounded;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _jumpHeld;

    private float _hurtTimer;
    private bool _invincible;
    private float _invincibleTimer;
    private const float HurtInvincibleDuration = 2f;

    public int Lives  = 3;
    public int Score  = 0;
    public int Coins  = 0;
    public float LevelTimer = 300f;
    public bool IsDead => _state == PlayerState.Dead;
    public bool IsVictory => _state == PlayerState.Victory;
    public PowerUpState PowerUp => _powerUp;
    public bool HitCeiling { get; private set; }

    // Projectile spawning
    public System.Action<Projectile>? OnSpawnProjectile;
    private float _fireCooldown;

    // Sprites / animations (populated in LoadContent)
    private Texture2D? _texture;
    private Dictionary<string, Animation> _animations = new();
    private Animation? _currentAnim;

    private Game1 _game;

    public Player(Game1 game, Vector2 startPosition)
    {
        _game     = game;
        Position  = startPosition;
    }

    public override AABB LocalBounds => _powerUp == PowerUpState.Small
        ? new AABB(-SmallW / 2f, -SmallH, SmallW, SmallH)
        : new AABB(-BigW   / 2f, -BigH,   BigW,   BigH);

    public override void LoadContent(ContentManager content)
    {
        try { _texture = content.Load<Texture2D>("Sprites/player"); } catch { }
        BuildAnimations();
    }

    private void BuildAnimations()
    {
        if (_texture == null) return;
        var ss = new Spritesheet(16, 16, _texture.Width / 16);
        _animations["idle_small"]  = ss.CreateAnimation(new[] { (0, 0) },             0.2f);
        _animations["walk_small"]  = ss.CreateAnimation(new[] { (1, 0), (2, 0) },     0.12f);
        _animations["jump_small"]  = ss.CreateAnimation(new[] { (3, 0) },             0.2f);
        _animations["idle_big"]    = ss.CreateAnimation(new[] { (0, 2) },             0.2f);
        _animations["walk_big"]    = ss.CreateAnimation(new[] { (1, 2), (2, 2) },     0.12f);
        _animations["jump_big"]    = ss.CreateAnimation(new[] { (3, 2) },             0.2f);
        _animations["dead"]        = ss.CreateAnimation(new[] { (4, 0) },             0.2f, PlayMode.Once);
        SetAnimation("idle_small");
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
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var input = _game.InputManager;

        if (_state == PlayerState.Dead)
        {
            _hurtTimer -= dt;
            _currentAnim?.Update(dt);
            return;
        }
        if (_state == PlayerState.Victory)
        {
            _currentAnim?.Update(dt);
            return;
        }

        LevelTimer -= dt;
        if (LevelTimer <= 0) { Die(); return; }

        HandleMovement(input, dt);
        HandleJump(input, dt);
        HandleFire(input, dt);

        HitCeiling = false;
        world.Step(ref Position, ref Velocity, LocalBounds, dt,
            out _grounded, out bool hitCeil, out _, out _);

        HitCeiling = hitCeil;

        UpdateCoyoteAndBuffer(dt);
        UpdateInvincibility(dt);
        UpdateState();
        UpdateAnimation();
        _currentAnim?.Update(dt);

        // Pit fall detection
        if (Position.Y > 1000) Die();
    }

    private void HandleMovement(InputManager input, float dt)
    {
        bool left  = input.IsActionHeld(InputAction.Left);
        bool right = input.IsActionHeld(InputAction.Right);
        bool run   = input.IsActionHeld(InputAction.Run);
        float targetSpeed = run ? RunSpeed : WalkSpeed;

        if (right)
        {
            FacingRight = true;
            Velocity.X = MathHelper.Clamp(Velocity.X + Acceleration * dt, -targetSpeed, targetSpeed);
        }
        else if (left)
        {
            FacingRight = false;
            Velocity.X = MathHelper.Clamp(Velocity.X - Acceleration * dt, -targetSpeed, targetSpeed);
        }
        else
        {
            // Decelerate
            if (Velocity.X > 0)
                Velocity.X = MathHelper.Max(0, Velocity.X - Deceleration * dt);
            else if (Velocity.X < 0)
                Velocity.X = MathHelper.Min(0, Velocity.X + Deceleration * dt);
        }
    }

    private void HandleJump(InputManager input, float dt)
    {
        if (input.IsActionPressed(InputAction.Jump))
            _jumpBufferTimer = JumpBuffer;
        else
            _jumpBufferTimer -= dt;

        bool canJump = (_grounded || _coyoteTimer > 0) && _jumpBufferTimer > 0;
        if (canJump)
        {
            Velocity.Y      = JumpForce;
            _grounded       = false;
            _coyoteTimer    = 0;
            _jumpBufferTimer = 0;
            _jumpHeld       = true;
            _game.AudioManager.PlaySfx("jump");
        }

        // Variable height: release early → shorter jump
        if (input.IsActionReleased(InputAction.Jump)) _jumpHeld = false;
        if (!_jumpHeld && Velocity.Y < -200f) Velocity.Y += 600f * dt;
    }

    private void HandleFire(InputManager input, float dt)
    {
        _fireCooldown -= dt;
        if (_powerUp == PowerUpState.Fire && input.IsActionPressed(InputAction.Fire) && _fireCooldown <= 0)
        {
            var proj = new Projectile(Position + new Vector2(FacingRight ? 12 : -12, -8f), FacingRight);
            OnSpawnProjectile?.Invoke(proj);
            _fireCooldown = 0.4f;
            _game.AudioManager.PlaySfx("fireball");
        }
    }

    private void UpdateCoyoteAndBuffer(float dt)
    {
        if (_grounded)
            _coyoteTimer = CoyoteTime;
        else
            _coyoteTimer -= dt;
    }

    private void UpdateInvincibility(float dt)
    {
        if (_invincible)
        {
            _invincibleTimer -= dt;
            if (_invincibleTimer <= 0) _invincible = false;
        }
    }

    private void UpdateState()
    {
        if (!_grounded)
            _state = Velocity.Y < 0 ? PlayerState.Jump : PlayerState.Fall;
        else if (System.Math.Abs(Velocity.X) > RunSpeed * 0.8f)
            _state = PlayerState.Run;
        else if (System.Math.Abs(Velocity.X) > 1f)
            _state = PlayerState.Walk;
        else
            _state = PlayerState.Idle;
    }

    private void UpdateAnimation()
    {
        string size = _powerUp == PowerUpState.Small ? "small" : "big";
        string key = _state switch
        {
            PlayerState.Jump or PlayerState.Fall => $"jump_{size}",
            PlayerState.Walk or PlayerState.Run  => $"walk_{size}",
            PlayerState.Dead                     => "dead",
            _                                    => $"idle_{size}"
        };
        SetAnimation(key);
    }

    public void TakeDamage()
    {
        if (_invincible) return;
        _game.AudioManager.PlaySfx("hurt");
        if (_powerUp == PowerUpState.Fire)  { _powerUp = PowerUpState.Big;   StartInvincible(); }
        else if (_powerUp == PowerUpState.Big)  { _powerUp = PowerUpState.Small; StartInvincible(); }
        else Die();
    }

    private void StartInvincible()
    {
        _invincible = true;
        _invincibleTimer = HurtInvincibleDuration;
    }

    public void Die()
    {
        if (_state == PlayerState.Dead) return;
        _state    = PlayerState.Dead;
        _hurtTimer = 3f;
        Lives--;
        Velocity  = new Vector2(0, -300f);
        _game.AudioManager.PlaySfx("death");
    }

    public void CollectCoin()
    {
        Coins++;
        Score += 100;
        if (Coins >= 100) { Coins -= 100; Lives++; }
        _game.AudioManager.PlaySfx("coin");
    }

    public void AddScore(int points) { Score += points; }

    public void ApplyPowerUp(PowerUpState pu)
    {
        if (pu > _powerUp)
        {
            _powerUp = pu;
            _game.AudioManager.PlaySfx("powerup");
        }
    }

    public void TriggerVictory()
    {
        _state    = PlayerState.Victory;
        Velocity  = Vector2.Zero;
        _game.AudioManager.PlaySfx("levelclear");
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null) return;
        if (_invincible && (int)(_invincibleTimer * 10) % 2 == 0) return; // blink

        var src = _currentAnim?.CurrentFrame ?? new Microsoft.Xna.Framework.Rectangle(0, 0, 16, 16);
        var dest = new Microsoft.Xna.Framework.Rectangle(
            (int)(Position.X - src.Width / 2f),
            (int)(Position.Y - src.Height),
            src.Width, src.Height);

        var effect = FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        spriteBatch.Draw(_texture, dest, src, Color.White, 0f, Vector2.Zero, effect, 0f);
    }
}
