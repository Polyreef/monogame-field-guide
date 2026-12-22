using System;
using Apos.Input;
using Microsoft.Xna.Framework.Input;

namespace LittleBlueHood;

// [snippet:Controls]
/// <summary>Which keys and buttons do what.</summary>
public static class Controls
{
    public static readonly ICondition Jump = new AnyCondition(
        new KeyboardCondition(Keys.Space),
        new KeyboardCondition(Keys.Up),
        new KeyboardCondition(Keys.W),
        new AnyGamePadCondition(GamePadButton.A));

    public static readonly ICondition Pause = new AnyCondition(
        new KeyboardCondition(Keys.Escape),
        new KeyboardCondition(Keys.P),
        new AnyGamePadCondition(GamePadButton.Start));

    // In menus.
    public static readonly ICondition Back = new AnyCondition(
        new KeyboardCondition(Keys.Escape),
        new AnyGamePadCondition(GamePadButton.B));

    private static readonly ICondition Left = new AnyCondition(
        new KeyboardCondition(Keys.Left),
        new KeyboardCondition(Keys.A),
        new AnyGamePadCondition(GamePadButton.Left));

    private static readonly ICondition Right = new AnyCondition(
        new KeyboardCondition(Keys.Right),
        new KeyboardCondition(Keys.D),
        new AnyGamePadCondition(GamePadButton.Right));

    /// <summary>-1 is full speed to the left, 1 is full speed to the right.</summary>
    public static float Movement()
    {
        float stick = InputHelper.NewGamePad[0].ThumbSticks.Left.X;
        if (MathF.Abs(stick) > 0.2f)
            return stick;
        return (Right.Held() ? 1f : 0f) - (Left.Held() ? 1f : 0f);
    }
}
// [/snippet:Controls]
