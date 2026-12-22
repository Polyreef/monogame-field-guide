using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameFeel;

// [snippet:Silhouette]
public static class Silhouette
{
    /// <summary>A white copy of a texture, with the same outline.</summary>
    public static Texture2D Create(GraphicsDevice device, Texture2D texture)
    {
        var pixels = new Color[texture.Width * texture.Height];
        texture.GetData(pixels);
        for (int i = 0; i < pixels.Length; i++)
        {
            byte a = pixels[i].A;
            pixels[i] = new Color(a, a, a, a);    // white, premultiplied by its alpha
        }
        var white = new Texture2D(device, texture.Width, texture.Height);
        white.SetData(pixels);
        return white;
    }
}
// [/snippet:Silhouette]

// [snippet:Squash]
/// <summary>Squash and stretch: a scale that springs back to normal.</summary>
public class Squash
{
    public Vector2 Scale = Vector2.One;

    public void Land() => Scale = new Vector2(1.3f, 0.7f);    // wide and short
    public void Jump() => Scale = new Vector2(0.75f, 1.25f);  // narrow and tall

    public void Update(float dt) =>
        Scale = Vector2.Lerp(Scale, Vector2.One, 1f - MathF.Exp(-12f * dt));

    /// <summary>Draws with the origin at the feet, which stay on the ground.</summary>
    public void Draw(SpriteBatch spriteBatch, Texture2D texture, Vector2 feet,
        Color color)
    {
        var origin = new Vector2(texture.Width / 2f, texture.Height);
        spriteBatch.Draw(texture, feet, null, color, 0f, origin, Scale,
            SpriteEffects.None, 0f);
    }
}
// [/snippet:Squash]
