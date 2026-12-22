using Apos.Input;
using Microsoft.Xna.Framework.Input;

namespace BrickBreaker;

// [snippet:Controls]
/// <summary>
/// The controls of the game. The rest of the code asks for actions, as in
/// Controls.Start.Pressed(), and never for keys or buttons.
/// </summary>
public static class Controls
{
    // Starts the game and launches the ball.
    public static readonly ICondition Start = new AnyCondition(
        new KeyboardCondition(Keys.Space),
        new KeyboardCondition(Keys.Enter),
        new MouseCondition(MouseButton.LeftButton),
        new AnyGamePadCondition(GamePadButton.A),
        new AnyGamePadCondition(GamePadButton.Start));

    public static readonly ICondition Pause = new AnyCondition(
        new KeyboardCondition(Keys.Escape),
        new KeyboardCondition(Keys.P),
        new AnyGamePadCondition(GamePadButton.Start));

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
        // The stick comes first, because it also knows how far it's pushed.
        float stick = InputHelper.NewGamePad[0].ThumbSticks.Left.X;
        if (stick != 0f)
            return stick;

        float move = 0f;
        if (Left.Held()) move -= 1f;
        if (Right.Held()) move += 1f;
        return move;
    }
}
// [/snippet:Controls]
