using Microsoft.Xna.Framework;
// [snippet:Tweens]
using System.Diagnostics.CodeAnalysis;
using MonoGame.Extended.Tweening;

public class Game1 : Game
{
    // Keep the parts of the library that are only found by name.
    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicConstructors,
        typeof(LinearTween<float>))]
    public Game1()
    {
        // …
    }
}
// [/snippet:Tweens]
