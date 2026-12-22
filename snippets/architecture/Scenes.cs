using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Architecture;

// [snippet:Scene]
/// <summary>One screen of the game: a menu, a level, a pause overlay...</summary>
public abstract class Scene
{
    protected Game Game { get; private set; }
    protected SceneManager Scenes { get; private set; }
    protected ContentManager Content { get; private set; }
    protected GraphicsDevice GraphicsDevice => Game.GraphicsDevice;

    /// <summary>
    /// True for scenes drawn on top of the one below, like a pause menu.
    /// </summary>
    public virtual bool IsOverlay => false;

    internal void Attach(Game game, SceneManager scenes)
    {
        Game = game;
        Scenes = scenes;
        // Each scene gets its own ContentManager, so leaving the scene
        // can unload exactly the assets it loaded.
        Content = new ContentManager(game.Services, game.Content.RootDirectory);
    }

    public virtual void LoadContent() { }
    public virtual void Update(GameTime gameTime) { }
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);

    public virtual void UnloadContent()
    {
        Content.Unload();
        Content.Dispose();
    }
}
// [/snippet:Scene]

// [snippet:SceneManager]
/// <summary>
/// A stack of scenes. Only the top one updates; overlays let the ones below show
/// through.
/// </summary>
public class SceneManager
{
    private readonly Game _game;
    private readonly List<Scene> _stack = new();
    // scene waiting to replace the whole stack
    private Scene _next;
    private bool _popRequested;
    private Scene _pushRequested;

    // Fading to black between scenes.
    private readonly Texture2D _pixel;
    private float _fade;                      // 0 = clear, 1 = black
    // fade units per second; 0 = no fade running
    private float _fadeSpeed;

    public SceneManager(Game game)
    {
        _game = game;
        _pixel = new Texture2D(game.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public Scene Current => _stack.Count > 0 ? _stack[^1] : null;

    /// <summary>
    /// Replaces every scene with a new one, fading through black if duration > 0.
    /// </summary>
    public void Change(Scene scene, float fadeSeconds = 0.25f)
    {
        _next = scene;
        _fadeSpeed = fadeSeconds > 0 ? 1f / fadeSeconds : 0f;
        if (_fadeSpeed == 0f)
            _fade = 1f;                       // switch on the next update
    }

    /// <summary>Puts a scene on top, such as a pause menu.</summary>
    public void Push(Scene scene) => _pushRequested = scene;

    /// <summary>Removes the top scene, returning to the one below.</summary>
    public void Pop() => _popRequested = true;

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        ApplyRequests();

        if (_next != null)
        {
            // Fading out: wait until the screen is black, then swap scenes.
            _fade = _fadeSpeed > 0 ? MathF.Min(1f, _fade + _fadeSpeed * dt) : 1f;
            if (_fade >= 1f)
            {
                while (_stack.Count > 0)
                    RemoveTop();
                Add(_next);
                _next = null;
            }
            return;                           // nothing updates during the fade-out
        }

        // Fading back in.
        _fade = _fadeSpeed > 0 ? MathF.Max(0f, _fade - _fadeSpeed * dt) : 0f;
        Current?.Update(gameTime);
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        // Start from the highest scene that isn't an overlay, then draw upwards.
        int first = _stack.Count - 1;
        while (first > 0 && _stack[first].IsOverlay)
            first--;
        for (int i = Math.Max(first, 0); i < _stack.Count; i++)
            _stack[i].Draw(gameTime, spriteBatch);

        if (_fade > 0f)
        {
            Rectangle screen = _game.GraphicsDevice.Viewport.Bounds;
            spriteBatch.Begin();
            spriteBatch.Draw(_pixel, screen, Color.Black * _fade);
            spriteBatch.End();
        }
    }

    // Changes are applied here, at the start of an update, never in the middle of
    // one: a scene that calls Pop() keeps running until its Update returns.
    private void ApplyRequests()
    {
        if (_popRequested)
        {
            _popRequested = false;
            if (_stack.Count > 0)
                RemoveTop();
        }
        if (_pushRequested != null)
        {
            Add(_pushRequested);
            _pushRequested = null;
        }
    }

    private void Add(Scene scene)
    {
        scene.Attach(_game, this);
        scene.LoadContent();
        _stack.Add(scene);
    }

    private void RemoveTop()
    {
        Scene top = _stack[^1];
        _stack.RemoveAt(_stack.Count - 1);
        top.UnloadContent();
    }
}
// [/snippet:SceneManager]
