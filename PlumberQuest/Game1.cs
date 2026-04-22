using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PlumberQuest.Core;

namespace PlumberQuest;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;

    // Internal resolution
    public const int InternalWidth = 640;
    public const int InternalHeight = 480;

    private RenderTarget2D _renderTarget = null!;

    public SceneManager SceneManager { get; private set; } = null!;
    public InputManager InputManager { get; private set; } = null!;
    public AudioManager AudioManager { get; private set; } = null!;

    public static Game1 Instance { get; private set; } = null!;

    /// <summary>Converts raw screen mouse position to internal 640x480 game coordinates.</summary>
    public Vector2 GameMousePosition
    {
        get
        {
            var vp = GraphicsDevice.Viewport;
            float scale = Math.Min((float)vp.Width / InternalWidth, (float)vp.Height / InternalHeight);
            float drawW = InternalWidth * scale;
            float drawH = InternalHeight * scale;
            float offsetX = (vp.Width - drawW) / 2f;
            float offsetY = (vp.Height - drawH) / 2f;
            var raw = InputManager.MousePosition;
            return new Vector2((raw.X - offsetX) / scale, (raw.Y - offsetY) / scale);
        }
    }

    public Game1()
    {
        Instance = this;
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();

        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);
    }

    protected override void Initialize()
    {
        InputManager = new InputManager();
        AudioManager = new AudioManager();
        SceneManager = new SceneManager(this);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _renderTarget = new RenderTarget2D(GraphicsDevice, InternalWidth, InternalHeight);

        AudioManager.LoadContent(Content);
        SceneManager.LoadContent(Content);
        SceneManager.PushScene(new Scenes.TitleScene(this));
    }

    protected override void Update(GameTime gameTime)
    {
        InputManager.Update();

        if (InputManager.IsActionPressed(InputAction.Pause) && SceneManager.ActiveScene is Scenes.LevelScene)
        {
            SceneManager.PushScene(new Scenes.PauseScene(this));
        }

        SceneManager.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Draw to internal render target
        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
        SceneManager.Draw(_spriteBatch, gameTime);
        _spriteBatch.End();

        // Scale to window
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        var viewport = GraphicsDevice.Viewport;
        float scaleX = (float)viewport.Width / InternalWidth;
        float scaleY = (float)viewport.Height / InternalHeight;
        float scale = Math.Min(scaleX, scaleY);
        float drawW = InternalWidth * scale;
        float drawH = InternalHeight * scale;
        float offsetX = (viewport.Width - drawW) / 2f;
        float offsetY = (viewport.Height - drawH) / 2f;

        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
        _spriteBatch.Draw(_renderTarget, new Rectangle((int)offsetX, (int)offsetY, (int)drawW, (int)drawH), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
