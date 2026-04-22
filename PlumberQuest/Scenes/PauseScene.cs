using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using PlumberQuest.UI;
using System.Collections.Generic;

namespace PlumberQuest.Scenes;

public class PauseScene : Scene
{
    private Menu _menu = new();
    private SpriteFont? _font;
    private Texture2D? _overlay;

    public PauseScene(Game1 game) : base(game) { }

    public override void LoadContent(ContentManager content)
    {
        _menu.LoadContent(content);
        _menu.SetItems(new List<string> { "RESUME", "QUIT TO TITLE" });
        try { _font = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
        Game.AudioManager.PauseMusic();
    }

    public override void OnPop()
    {
        Game.AudioManager.ResumeMusic();
    }

    public override void Update(GameTime gameTime)
    {
        var input = Game.InputManager;
        if (input.IsActionPressed(InputAction.Pause) || input.IsActionPressed(InputAction.Back))
        {
            Game.SceneManager.PopScene();
            return;
        }
        if (input.IsActionPressed(InputAction.Left))  _menu.MoveUp();
        if (input.IsActionPressed(InputAction.Right)) _menu.MoveDown();

        if (input.IsActionPressed(InputAction.Confirm) || input.IsActionPressed(InputAction.Jump))
        {
            if (_menu.SelectedIndex == 0) Game.SceneManager.PopScene();
            else                          Game.SceneManager.ReplaceScene(new TitleScene(Game));
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Semi-transparent overlay (drawn on top of level scene)
        var tex = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
        tex.SetData(new[] { new Color(0, 0, 0, 160) });
        spriteBatch.Draw(tex, new Rectangle(0, 0, Game1.InternalWidth, Game1.InternalHeight), Color.White);
        tex.Dispose();

        if (_font != null)
        {
            spriteBatch.DrawString(_font, "PAUSED", new Vector2(280, 180), Color.Yellow);
            _menu.Draw(spriteBatch, new Vector2(270, 230));
        }
    }
}
