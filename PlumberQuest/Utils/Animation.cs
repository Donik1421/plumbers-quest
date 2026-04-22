using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace PlumberQuest.Utils;

public enum PlayMode { Loop, Once, PingPong }

public class Animation
{
    private readonly List<Rectangle> _frames;
    private readonly float _frameDuration;
    private PlayMode _mode;
    private float _timer;
    private int _currentFrame;
    private int _pingDir = 1;
    public bool Finished { get; private set; }

    public Animation(List<Rectangle> frames, float frameDuration, PlayMode mode = PlayMode.Loop)
    {
        _frames       = frames;
        _frameDuration = frameDuration;
        _mode          = mode;
    }

    public void Reset()
    {
        _timer        = 0;
        _currentFrame = 0;
        _pingDir      = 1;
        Finished      = false;
    }

    public void Update(float dt)
    {
        if (Finished) return;
        _timer += dt;
        if (_timer >= _frameDuration)
        {
            _timer -= _frameDuration;
            Advance();
        }
    }

    private void Advance()
    {
        switch (_mode)
        {
            case PlayMode.Loop:
                _currentFrame = (_currentFrame + 1) % _frames.Count;
                break;
            case PlayMode.Once:
                if (_currentFrame < _frames.Count - 1) _currentFrame++;
                else Finished = true;
                break;
            case PlayMode.PingPong:
                _currentFrame += _pingDir;
                if (_currentFrame >= _frames.Count - 1 || _currentFrame <= 0)
                    _pingDir = -_pingDir;
                break;
        }
    }

    public Rectangle CurrentFrame => _frames[_currentFrame];
}
