using Microsoft.Xna.Framework;

// [snippet:ViewMatrix]
public static class ViewMatrix
{
    /// <summary>What a camera's view matrix is made of.</summary>
    public static Matrix Create(Vector2 center, float rotation, float zoom,
        Vector2 viewSize)
    {
        // Read from top to bottom:
        return Matrix.CreateTranslation(-center.X, -center.Y, 0f) // center to (0, 0)
            * Matrix.CreateRotationZ(rotation)                    // turn around it
            * Matrix.CreateScale(zoom, zoom, 1f)                  // scale around it
            * Matrix.CreateTranslation(viewSize.X / 2f, viewSize.Y / 2f, 0f);
                                                      // (0, 0) to the view's middle
    }
}
// [/snippet:ViewMatrix]
