using System;
using Microsoft.Xna.Framework.Graphics;

namespace LittleBlueHood;

// Only holds the region below: checkpoint.txt puts it into World/LevelView.cs.
public class LevelViewStubs : IDisposable
{
    // [snippet:Light]
    // Part 2 lights the mine. The other two levels don't need this.
    private readonly LightMap _light = null;
    private void SetUpLight() { }
    private void DrawLight(SpriteBatch batch) { }
    public void Dispose() { }
    // [/snippet:Light]
}
