// A short example from the UI chapter, compiled inside a game class.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UI;

public class UiScaleExample : Game
{
    private SpriteBatch _spriteBatch;

    protected override void Draw(GameTime gameTime)
    {
        // [snippet:UiScale]
        int uiScale = Math.Max(1, GraphicsDevice.Viewport.Height / 360);
        _spriteBatch.Begin(transformMatrix: Matrix.CreateScale(uiScale));
        // Lay out the UI in a (width / uiScale) x (height / uiScale) area,
        // and divide the mouse position by uiScale before testing buttons.
        // [/snippet:UiScale]
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
