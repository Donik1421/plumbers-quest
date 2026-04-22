using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Physics;
using PlumberQuest.Utils;
using System.Collections.Generic;

namespace PlumberQuest.Entities;

public class Coin : Entity
{
    private Texture2D? _texture;
    private Animation? _anim;
    public bool Collected { get; private set; }

    public Coin(Vector2 position) { Position = position; }

    public override AABB LocalBounds => new(-6, -12, 12, 12);

    public override void LoadContent(ContentManager content)
    {
        try
        {
            _texture = content.Load<Texture2D>("Sprites/coin");
            var ss   = new Spritesheet(16, 16, _texture.Width / 16);
            _anim    = ss.CreateAnimation(new[] { (0, 0), (1, 0), (2, 0), (3, 0) }, 0.1f);
        }
        catch { }
    }

    public void Collect(Player player)
    {
        if (Collected) return;
        Collected = true;
        IsAlive   = false;
        player.CollectCoin();
    }

    public override void Update(GameTime gameTime, PhysicsWorld world)
    {
        _anim?.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_texture == null || Collected) return;
        var src  = _anim?.CurrentFrame ?? new Microsoft.Xna.Framework.Rectangle(0, 0, 16, 16);
        var dest = new Microsoft.Xna.Framework.Rectangle(
            (int)(Position.X - 8), (int)(Position.Y - 12), src.Width, src.Height);
        spriteBatch.Draw(_texture, dest, src, Color.White);
    }
}
