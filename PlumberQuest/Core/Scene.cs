using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PlumberQuest.Core;

public abstract class Scene
{
    protected Game1 Game { get; }

    protected Scene(Game1 game)
    {
        Game = game;
    }

    public virtual void LoadContent(ContentManager content) { }
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(SpriteBatch spriteBatch, GameTime gameTime);
    public virtual void OnPush() { }
    public virtual void OnPop() { }
    public virtual void OnCover() { }
    public virtual void OnUncover() { }
}
