using System;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace NeonSwarm;

// [snippet:OptionsScreen]
/// <summary>The player's options. It opens over the title or the pause menu.</summary>
public class OptionsScreen : MenuScreen
{
    private CheckBox _fullscreen;
    private bool _musicWasPaused;

    public OptionsScreen(NeonSwarmGame game)
        : base(game, Theme.GlowingText("Options", Theme.HeadingSize, Palette.Text)) { }

    public override void LoadContent()
    {
        AddShade();
        base.LoadContent();

        Settings settings = Game.Settings;
        Slider music = AddSlider("Music", settings.MusicVolume,
            value => settings.MusicVolume = value);
        AddSlider("Sound effects", settings.EffectsVolume,
            value => settings.EffectsVolume = value);
        AddSlider("Screen shake", settings.ShakeStrength,
            value => settings.ShakeStrength = value);

        _fullscreen = new CheckBox { Text = "Fullscreen", Width = 280 };
        _fullscreen.Click += (_, _) => Game.ToggleFullscreen();
        Add(_fullscreen.Visual);
        AddButton("Back", GoBack);
        music.IsFocused = true;

        // The pause menu stops the music, but here you want to hear its volume.
        _musicWasPaused = MediaPlayer.State == MediaState.Paused;
        if (_musicWasPaused)
            MediaPlayer.Resume();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        // F11 can change this too, so always show what's true.
        _fullscreen.IsChecked = Game.Settings.Fullscreen;
    }

    public override void UnloadContent()
    {
        base.UnloadContent();
        Game.Settings.Save();
        if (_musicWasPaused)
            MediaPlayer.Pause();
    }

    private Slider AddSlider(string text, float value, Action<float> onChange)
    {
        Add(new Label { Text = text }.Visual);
        var slider = new Slider
            { Width = 280, Minimum = 0, Maximum = 1, SmallChange = 0.1, Value = value };
        slider.ValueChanged += (_, _) =>
        {
            onChange((float)slider.Value);
            Game.ApplySettings();             // so that you hear it immediately
        };
        Add(slider.Visual);
        return slider;
    }

    protected override void GoBack() => ScreenManager.CloseScreen();
}
// [/snippet:OptionsScreen]
