using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace PlumberQuest.Utils;

/// <summary>Slices a spritesheet texture into named animations.</summary>
public class Spritesheet
{
    private readonly int _tileW;
    private readonly int _tileH;
    private readonly int _sheetColumns;

    public Spritesheet(int tileWidth, int tileHeight, int sheetColumns)
    {
        _tileW         = tileWidth;
        _tileH         = tileHeight;
        _sheetColumns  = sheetColumns;
    }

    /// <summary>Create an animation from a list of (col, row) tile indices.</summary>
    public Animation CreateAnimation(IEnumerable<(int col, int row)> tiles,
                                     float frameDuration,
                                     PlayMode mode = PlayMode.Loop)
    {
        var frames = new List<Rectangle>();
        foreach (var (col, row) in tiles)
            frames.Add(new Rectangle(col * _tileW, row * _tileH, _tileW, _tileH));
        return new Animation(frames, frameDuration, mode);
    }

    public Rectangle GetTile(int col, int row) =>
        new(col * _tileW, row * _tileH, _tileW, _tileH);
}
