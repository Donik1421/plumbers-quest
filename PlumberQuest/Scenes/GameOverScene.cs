using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using PlumberQuest.UI;
using System.Collections.Generic;

namespace PlumberQuest.Scenes;

public class GameOverScene : Scene
{
    private SpriteFont? _font;
    private Menu _menu = new();
    private int _finalScore;
    private float _autoTimer = 5f;

    public GameOverScene(Game1 game, int score) : base(game)
    {
        _finalScore = score;
    }

    public override void LoadContent(ContentManager content)
    {
        try { _font = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
        _menu.LoadContent(content);
        _menu.SetItems(new List<string> { "TRY AGAIN", "TITLE SCREEN" });
        Game.AudioManager.PlayMusic(content, "Music/gameover");
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _autoTimer -= dt;
        if (_autoTimer <= 0) { Game.SceneManager.ReplaceScene(new TitleScene(Game)); return; }

        var input = Game.InputManager;
        if (input.IsActionPressed(InputAction.Left))  _menu.MoveUp();
        if (input.IsActionPressed(InputAction.Right)) _menu.MoveDown();
        if (input.IsActionPressed(InputAction.Confirm) || input.IsActionPressed(InputAction.Jump))
        {
            if (_menu.SelectedIndex == 0)
                Game.SceneManager.ReplaceScene(new LevelScene(Game, "Levels/1-1", "WORLD 1-1"));
            else
                Game.SceneManager.ReplaceScene(new TitleScene(Game));
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        var tex = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
        tex.SetData(new[] { Color.Black });
        spriteBatch.Draw(tex, new Rectangle(0, 0, Game1.InternalWidth, Game1.InternalHeight), Color.White);
        tex.Dispose();

        if (_font != null)
        {
            spriteBatch.DrawString(_font, "GAME OVER",                     new Vector2(230, 160), Color.Red);
            spriteBatch.DrawString(_font, $"SCORE: {_finalScore:D6}",      new Vector2(240, 195), Color.White);
            _menu.Draw(spriteBatch, new Vector2(264, 240));
        }
    }
}
