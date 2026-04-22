using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace PlumberQuest.Core;

public class SceneManager
{
    private readonly Game1 _game;
    private readonly Stack<Scene> _scenes = new();
    private Scene? _pendingPush;
    private bool _pendingPop;
    private Scene? _pendingReplace;

    public Scene? ActiveScene => _scenes.Count > 0 ? _scenes.Peek() : null;

    public SceneManager(Game1 game)
    {
        _game = game;
    }

    public void LoadContent(ContentManager content) { }

    public void PushScene(Scene scene)
    {
        _pendingPush = scene;
    }

    public void PopScene()
    {
        _pendingPop = true;
    }

    public void ReplaceScene(Scene scene)
    {
        _pendingReplace = scene;
    }

    public void Update(GameTime gameTime)
    {
        // Apply pending transitions
        if (_pendingReplace != null)
        {
            if (_scenes.Count > 0)
            {
                _scenes.Pop().OnPop();
            }
            _pendingReplace.LoadContent(_game.Content);
            _pendingReplace.OnPush();
            _scenes.Push(_pendingReplace);
            _pendingReplace = null;
        }
        else if (_pendingPush != null)
        {
            ActiveScene?.OnCover();
            _pendingPush.LoadContent(_game.Content);
            _pendingPush.OnPush();
            _scenes.Push(_pendingPush);
            _pendingPush = null;
        }
        else if (_pendingPop)
        {
            if (_scenes.Count > 0)
            {
                _scenes.Pop().OnPop();
                ActiveScene?.OnUncover();
            }
            _pendingPop = false;
        }

        ActiveScene?.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Draw all scenes (bottom-up); only top receives Update but all can draw
        var list = new List<Scene>(_scenes);
        list.Reverse();
        foreach (var scene in list)
        {
            scene.Draw(spriteBatch, gameTime);
        }
    }
}
