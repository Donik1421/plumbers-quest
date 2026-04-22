using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using System.Collections.Generic;

namespace PlumberQuest.Scenes;

public class VictoryScene : Scene
{
    private SpriteFont? _font;
    private float _timer = 6f;

    public VictoryScene(Game1 game) : base(game) { }

    public override void LoadContent(ContentManager content)
    {
        try { _font = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
        Game.AudioManager.PlayMusic(content, "Music/victory");
    }

    public override void Update(GameTime gameTime)
    {
        _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_timer <= 0 || Game.InputManager.IsActionPressed(InputAction.Confirm))
            Game.SceneManager.ReplaceScene(new TitleScene(Game));
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        var tex = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
        tex.SetData(new[] { new Color(30, 30, 80) });
        spriteBatch.Draw(tex, new Rectangle(0, 0, Game1.InternalWidth, Game1.InternalHeight), Color.White);
        tex.Dispose();

        if (_font != null)
        {
            spriteBatch.DrawString(_font, "CONGRATULATIONS!",     new Vector2(180, 180), Color.Yellow);
            spriteBatch.DrawString(_font, "YOU SAVED THE KINGDOM!", new Vector2(175, 210), Color.White);
            spriteBatch.DrawString(_font, "Press ENTER to continue", new Vector2(195, 260), Color.Gray);
        }
    }
}
