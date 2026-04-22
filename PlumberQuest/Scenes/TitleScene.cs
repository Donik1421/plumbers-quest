using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Core;
using PlumberQuest.UI;
using System.Collections.Generic;

namespace PlumberQuest.Scenes;

public class TitleScene : Scene
{
    private Texture2D? _background;
    private SpriteFont? _font;
    private Texture2D? _pixel;
    private Menu _menu = new();

    public TitleScene(Game1 game) : base(game) { }

    public override void LoadContent(ContentManager content)
    {
        try { _background = content.Load<Texture2D>("Backgrounds/title"); } catch { }
        try { _font = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _menu.LoadContent(content);
        _menu.SetItems(new List<string> { "START GAME", "OPTIONS", "QUIT" });
        Game.AudioManager.PlayMusic(content, "Music/title");
    }

    private static readonly Vector2 MenuOrigin = new Vector2(260, 220);

    public override void Update(GameTime gameTime)
    {
        var input = Game.InputManager;

        // Keyboard / gamepad navigation
        if (input.IsActionPressed(InputAction.Up) || input.IsActionPressed(InputAction.Left))
            _menu.MoveUp();
        if (input.IsActionPressed(InputAction.Down) || input.IsActionPressed(InputAction.Crouch))
            _menu.MoveDown();

        // Mouse hover
        var mousePos = Game.GameMousePosition;
        _menu.SetHoveredItem(MenuOrigin, mousePos);

        // Confirm: Enter key, Z key, or left mouse click on a menu item
        bool confirm = input.IsActionPressed(InputAction.Confirm)
                    || input.IsActionPressed(InputAction.Jump)
                    || (input.IsLeftClickPressed() && _menu.HitTestItem(MenuOrigin, mousePos) >= 0);

        if (confirm)
        {
            switch (_menu.SelectedIndex)
            {
                case 0: Game.SceneManager.ReplaceScene(new LevelScene(Game, "Levels/1-1", "WORLD 1-1")); break;
                case 1: /* options stub */ break;
                case 2: Game.Exit(); break;
            }
        }
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        if (_background != null)
            spriteBatch.Draw(_background, new Rectangle(0, 0, Game1.InternalWidth, Game1.InternalHeight), Color.White);
        else if (_pixel != null)
            spriteBatch.Draw(_pixel, new Rectangle(0, 0, Game1.InternalWidth, Game1.InternalHeight), Color.SkyBlue);

        // Title text
        if (_font != null)
        {
            spriteBatch.DrawString(_font, "PLUMBER QUEST", new Vector2(180, 80), Color.Yellow);
            _menu.Draw(spriteBatch, new Vector2(260, 220));
        }
        else if (_pixel != null)
        {
            // Font not loaded — draw a placeholder title bar
            spriteBatch.Draw(_pixel, new Rectangle(100, 70, 440, 40), Color.DarkBlue);
            _menu.Draw(spriteBatch, new Vector2(260, 220));
        }
    }
}
