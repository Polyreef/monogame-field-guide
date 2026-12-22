// [snippet:NewFile]
using System;                    // 1. the using lines
using Microsoft.Xna.Framework;

namespace HelloMonoGame;         // 2. the same namespace as in Game1.cs

public class Hero                // 3. the class
{
    public Vector2 Position;
}
// [/snippet:NewFile]

public class HeroExample
{
    private Vector2 _position;

    // [snippet:NeedsUsing]
    private readonly Random _random = new();

    private void Appear() => _position = new Vector2(_random.Next(800), 100);
    // [/snippet:NeedsUsing]
}
