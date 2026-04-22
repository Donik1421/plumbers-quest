using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PlumberQuest.Entities;

namespace PlumberQuest.UI;

public class HUD
{
    private SpriteFont? _font;
    private Texture2D? _coinIcon;

    public void LoadContent(ContentManager content)
    {
        try { _font     = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
        try { _coinIcon = content.Load<Texture2D>("Sprites/coin"); } catch { }
    }

    public void Draw(SpriteBatch sb, Player player, string worldName)
    {
        if (_font == null) return;

        int y = 4;
        sb.DrawString(_font, $"SCORE {player.Score:D6}", new Vector2(4, y), Color.White);
        sb.DrawString(_font, $"x{player.Coins:D2}",     new Vector2(160, y), Color.White);
        sb.DrawString(_font, worldName,                  new Vector2(300, y), Color.White);
        sb.DrawString(_font, $"TIME {(int)player.LevelTimer}", new Vector2(450, y), Color.White);
        sb.DrawString(_font, $"LIVES x{player.Lives}",  new Vector2(560, y), Color.White);

        if (_coinIcon != null)
            sb.Draw(_coinIcon, new Rectangle(150, y, 10, 10), new Rectangle(0, 0, 16, 16), Color.White);
    }
}
