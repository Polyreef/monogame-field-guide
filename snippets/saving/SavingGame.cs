using System;
using Microsoft.Xna.Framework;

namespace Saving;

public class SavingGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    public SavingGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Startup]
    private Settings _settings;
    private SaveData _save;
    private bool _canContinue;

    protected override void Initialize()
    {
        _settings = SaveSystem.LoadSettings();          // defaults on the first run
        _graphics.IsFullScreen = _settings.Fullscreen;
        _graphics.ApplyChanges();

        _save = SaveSystem.Load();
        _canContinue = _save != null;                   // offer "Continue" on the title
        _save ??= new SaveData();
        base.Initialize();
    }
    // [/snippet:Startup]

    // [snippet:WhenToSave]
    private void OnCheckpointReached(Vector2 position)
    {
        _save.Checkpoint = position;
        SaveSystem.Save(_save);
    }

    // Phones can close a game in the background without warning, so save
    // whenever the game loses focus, not only when it exits.
    protected override void OnDeactivated(object sender, EventArgs args)
    {
        SaveSystem.Save(_save);
        base.OnDeactivated(sender, args);
    }

    protected override void OnExiting(object sender, ExitingEventArgs args)
    {
        SaveSystem.Save(_save);
        base.OnExiting(sender, args);
    }
    // [/snippet:WhenToSave]
}
