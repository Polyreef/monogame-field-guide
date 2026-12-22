using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

// [snippet:MenuInput]
/// <summary>The buttons every menu screen understands.</summary>
public static class MenuInput
{
    // Alt+Enter switches to fullscreen, so it shouldn't also press a menu button.
    public static bool Confirm =>
        (Input.WasPressed(Keys.Enter) && !AltDown) || Input.WasPressed(Keys.Space)
        || Input.WasPressed(Buttons.A) || Input.WasPressed(Buttons.Start);

    public static bool Back =>
        Input.WasPressed(Keys.Escape) || Input.WasPressed(Buttons.B)
        || Input.WasPressed(Buttons.Back);

    public static bool AltDown =>
        Input.IsDown(Keys.LeftAlt) || Input.IsDown(Keys.RightAlt);
}
// [/snippet:MenuInput]
