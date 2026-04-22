using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace PlumberQuest.UI;

public class Menu
{
    private SpriteFont? _font;
    private List<string> _items = new();
    private int _selected;
    private Color _normalColor  = Color.White;
    private Color _selectedColor = Color.Yellow;

    public int SelectedIndex => _selected;
    public string SelectedItem => _items.Count > 0 ? _items[_selected] : "";

    public void SetItems(List<string> items) { _items = items; _selected = 0; }

    public void LoadContent(ContentManager content)
    {
        try { _font = content.Load<SpriteFont>("Fonts/pixel"); } catch { }
    }

    public void MoveUp()   => _selected = (_selected - 1 + _items.Count) % _items.Count;
    public void MoveDown() => _selected = (_selected + 1) % _items.Count;

    /// <summary>Returns the item index the point falls on, or -1.</summary>
    public int HitTestItem(Vector2 origin, Vector2 point)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            float itemW = _font != null ? _font.MeasureString(_items[i]).X : 120f;
            float itemH = _font != null ? _font.MeasureString(_items[i]).Y : 16f;
            var rect = new Rectangle((int)origin.X, (int)(origin.Y + i * 20), (int)itemW, (int)itemH);
            if (rect.Contains((int)point.X, (int)point.Y))
                return i;
        }
        return -1;
    }

    /// <summary>Highlights the item under the cursor (call every frame with mouse pos).</summary>
    public void SetHoveredItem(Vector2 origin, Vector2 point)
    {
        int hit = HitTestItem(origin, point);
        if (hit >= 0) _selected = hit;
    }

    public void Draw(SpriteBatch sb, Vector2 origin)
    {
        if (_font == null) return;
        for (int i = 0; i < _items.Count; i++)
        {
            var color = i == _selected ? _selectedColor : _normalColor;
            sb.DrawString(_font, _items[i], origin + new Vector2(0, i * 20), color);
        }
    }
}
