using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;

namespace PlumberQuest.Core;

public enum InputAction
{
    Left,
    Right,
    Up,
    Down,
    Jump,
    Run,
    Fire,
    Pause,
    Confirm,
    Back,
    Crouch
}

public class InputManager
{
    private KeyboardState _current;
    private KeyboardState _previous;
    private GamePadState _padCurrent;
    private GamePadState _padPrevious;
    private MouseState _mouseCurrent;
    private MouseState _mousePrevious;

    private readonly Dictionary<InputAction, Keys> _keyBindings = new()
    {
        { InputAction.Left,    Keys.Left },
        { InputAction.Right,   Keys.Right },
        { InputAction.Up,      Keys.Up },
        { InputAction.Down,    Keys.Down },
        { InputAction.Jump,    Keys.Z },
        { InputAction.Run,     Keys.X },
        { InputAction.Fire,    Keys.X },
        { InputAction.Pause,   Keys.Escape },
        { InputAction.Confirm, Keys.Enter },
        { InputAction.Back,    Keys.Back },
        { InputAction.Crouch,  Keys.Down }
    };

    private readonly Dictionary<InputAction, Buttons> _padBindings = new()
    {
        { InputAction.Left,    Buttons.DPadLeft },
        { InputAction.Right,   Buttons.DPadRight },
        { InputAction.Up,      Buttons.DPadUp },
        { InputAction.Down,    Buttons.DPadDown },
        { InputAction.Jump,    Buttons.A },
        { InputAction.Run,     Buttons.B },
        { InputAction.Fire,    Buttons.B },
        { InputAction.Pause,   Buttons.Start },
        { InputAction.Confirm, Buttons.A },
        { InputAction.Back,    Buttons.B },
        { InputAction.Crouch,  Buttons.DPadDown }
    };

    public Vector2 MousePosition => new Vector2(_mouseCurrent.X, _mouseCurrent.Y);

    public bool IsLeftClickPressed() =>
        _mouseCurrent.LeftButton == ButtonState.Pressed &&
        _mousePrevious.LeftButton == ButtonState.Released;

    public void Update()
    {
        _previous = _current;
        _current = Keyboard.GetState();
        _padPrevious = _padCurrent;
        _padCurrent = GamePad.GetState(PlayerIndex.One);
        _mousePrevious = _mouseCurrent;
        _mouseCurrent = Mouse.GetState();
    }

    public bool IsActionHeld(InputAction action)
    {
        bool kb = _keyBindings.TryGetValue(action, out var key) && _current.IsKeyDown(key);
        bool gp = _padBindings.TryGetValue(action, out var btn) && _padCurrent.IsButtonDown(btn);

        // Also support left thumbstick for movement
        if (action == InputAction.Left)  gp |= _padCurrent.ThumbSticks.Left.X < -0.3f;
        if (action == InputAction.Right) gp |= _padCurrent.ThumbSticks.Left.X >  0.3f;
        if (action == InputAction.Up)    gp |= _padCurrent.ThumbSticks.Left.Y >  0.3f;
        if (action == InputAction.Down)  gp |= _padCurrent.ThumbSticks.Left.Y < -0.3f;

        return kb || gp;
    }

    public bool IsActionPressed(InputAction action)
    {
        bool kb = _keyBindings.TryGetValue(action, out var key)
                  && _current.IsKeyDown(key) && _previous.IsKeyUp(key);
        bool gp = _padBindings.TryGetValue(action, out var btn)
                  && _padCurrent.IsButtonDown(btn) && _padPrevious.IsButtonUp(btn);
        return kb || gp;
    }

    public bool IsActionReleased(InputAction action)
    {
        bool kb = _keyBindings.TryGetValue(action, out var key)
                  && _current.IsKeyUp(key) && _previous.IsKeyDown(key);
        bool gp = _padBindings.TryGetValue(action, out var btn)
                  && _padCurrent.IsButtonUp(btn) && _padPrevious.IsButtonDown(btn);
        return kb || gp;
    }
}
