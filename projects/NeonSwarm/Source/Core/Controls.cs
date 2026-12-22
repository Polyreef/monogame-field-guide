// From the Input chapter of the MonoGame Field Guide, with this game's actions.
using System.Collections.Generic;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

// [snippet:Controls]
public enum GameAction { Left, Right, Up, Down, Fire, Pause, Back }

/// <summary>
/// All controls of the game. The rest of the code asks for actions, as in
/// controls[GameAction.Fire].Held(), and never for keys.
/// </summary>
public class Controls
{
    public static Dictionary<GameAction, List<Keys>> DefaultKeys() => new()
    {
        [GameAction.Left] = new() { Keys.A, Keys.Left },
        [GameAction.Right] = new() { Keys.D, Keys.Right },
        [GameAction.Up] = new() { Keys.W, Keys.Up },
        [GameAction.Down] = new() { Keys.S, Keys.Down },
        [GameAction.Fire] = new() { Keys.Space },
        [GameAction.Pause] = new() { Keys.Escape, Keys.P },
        [GameAction.Back] = new() { Keys.Escape },
    };

    private static readonly Dictionary<GameAction, GamePadButton> PadButtons = new()
    {
        [GameAction.Left] = GamePadButton.Left,      // Left to Down are the D-pad
        [GameAction.Right] = GamePadButton.Right,
        [GameAction.Up] = GamePadButton.Up,
        [GameAction.Down] = GamePadButton.Down,
        [GameAction.Fire] = GamePadButton.RightShoulder,
        [GameAction.Pause] = GamePadButton.Start,
        [GameAction.Back] = GamePadButton.B,
    };
    // [/snippet:Controls]

    // [snippet:HiddenKeyMap]
    private readonly Dictionary<GameAction, ICondition> _conditions = new();

    public Controls(Dictionary<GameAction, List<Keys>> keyMap)
    {
        KeyMap = keyMap;
        // Settings saved by an older version don't have the newest actions.
        foreach (var (action, keys) in DefaultKeys())
            KeyMap.TryAdd(action, keys);
        CreateConditions();
    }

    /// <summary>The keys for each action: plain data that you can save.</summary>
    public Dictionary<GameAction, List<Keys>> KeyMap { get; }

    public ICondition this[GameAction action] => _conditions[action];
    // [/snippet:HiddenKeyMap]

    // [snippet:Conditions]
    // One condition for each action. It's true if any of its inputs is.
    private void CreateConditions()
    {
        foreach (var (action, keys) in KeyMap)
        {
            var inputs = new List<ICondition>
            {
                new AnyGamePadCondition(PadButtons[action]),
            };
            foreach (Keys key in keys)
                inputs.Add(new KeyboardCondition(key));
            if (action == GameAction.Fire)
                inputs.Add(new MouseCondition(MouseButton.LeftButton));
            _conditions[action] = new AnyCondition(inputs.ToArray());
        }
    }
    // [/snippet:Conditions]

    // [snippet:HiddenMovement]
    /// <summary>Gives an action a new key, and takes it from all others.</summary>
    public void Rebind(GameAction action, Keys key)
    {
        foreach (List<Keys> keys in KeyMap.Values)
            keys.Remove(key);
        KeyMap[action] = new List<Keys> { key };
        CreateConditions();
    }

    /// <summary>
    /// The direction to move in. Its length is 0 to 1, and +Y is down.
    /// </summary>
    public Vector2 Movement()
    {
        // The stick comes first, because it also knows how far it's pushed.
        Vector2 stick = InputHelper.NewGamePad[0].ThumbSticks.Left;
        if (stick != Vector2.Zero)
            return new Vector2(stick.X, -stick.Y);     // a stick's +Y is up

        Vector2 move = Vector2.Zero;
        if (this[GameAction.Left].Held()) move.X -= 1f;
        if (this[GameAction.Right].Held()) move.X += 1f;
        if (this[GameAction.Up].Held()) move.Y -= 1f;
        if (this[GameAction.Down].Held()) move.Y += 1f;
        if (move != Vector2.Zero)
            move.Normalize();                          // diagonals aren't faster
        return move;
    }
    // [/snippet:HiddenMovement]
// [snippet:Controls]
}
// [/snippet:Controls]
