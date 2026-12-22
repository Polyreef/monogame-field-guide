// Copied from the Architecture chapter of the MonoGame Field Guide.
using Microsoft.Xna.Framework;
using MonoGame.Extended.Screens;
using MonoGame.Extended.Screens.Transitions;

namespace LittleBlueHood;

public static class ScreenManagerExtensions
{
    /// <summary>Fades out, closes all screens, shows the next one, fades in.</summary>
    public static void SwitchTo(this ScreenManager screens, GameScreen next,
        float seconds = 0.5f)
    {
        var fade = new FadeTransition(next.GraphicsDevice, Color.Black, seconds);
        // StateChanged comes halfway, when everything is black.
        fade.StateChanged += (_, _) => screens.ClearScreens();
        screens.ShowScreen(next, fade);
    }
}
