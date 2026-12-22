// A short example from the drawing sprites chapter, compiled inside a game class.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DrawingSprites;

public class BeginOptionsExample : Game
{
    private SpriteBatch _spriteBatch;

    protected override void Draw(GameTime gameTime)
    {
        // [snippet:BeginOptions]
        _spriteBatch.Begin(
            sortMode: SpriteSortMode.Deferred,
            blendState: BlendState.AlphaBlend,
            samplerState: SamplerState.PointClamp,
            depthStencilState: null,      // depth testing, rarely used in 2D
            rasterizerState: null,        // e.g. scissor rectangles for clipping UI
            effect: null,                 // a custom shader: see the Shaders chapter
            transformMatrix: null);       // pans, zooms and rotates: see the Camera chapter
        // [/snippet:BeginOptions]
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
