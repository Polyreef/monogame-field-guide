using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Basics3D;

// [snippet:Cube]
public static class Shapes
{
    /// <summary>A cube from -0.5 to 0.5 on every axis. Each face has its own four
    /// corners, so that each can have its own normal and texture corners.</summary>
    public static (VertexPositionNormalTexture[] Vertices, short[] Indices) Cube()
    {
        var vertices = new List<VertexPositionNormalTexture>();
        var indices = new List<short>();

        // Each face: the way it points, and which ways are "right" and "up"
        // when you look at it from outside.
        AddFace(Vector3.Backward, Vector3.Right, Vector3.Up);     // front (+Z)
        AddFace(Vector3.Forward, Vector3.Left, Vector3.Up);       // back (-Z)
        AddFace(Vector3.Right, Vector3.Forward, Vector3.Up);      // right (+X)
        AddFace(Vector3.Left, Vector3.Backward, Vector3.Up);      // left (-X)
        AddFace(Vector3.Up, Vector3.Right, Vector3.Forward);      // top (+Y)
        AddFace(Vector3.Down, Vector3.Right, Vector3.Backward);   // bottom (-Y)
        return (vertices.ToArray(), indices.ToArray());

        void AddFace(Vector3 normal, Vector3 right, Vector3 up)
        {
            var center = normal * 0.5f;
            right *= 0.5f;
            up *= 0.5f;
            short first = (short)vertices.Count;
            // Texture coordinates: (0, 0) is the texture's top-left corner.
            vertices.Add(new(center - right + up, normal, new Vector2(0, 0)));
            vertices.Add(new(center + right + up, normal, new Vector2(1, 0)));
            vertices.Add(new(center + right - up, normal, new Vector2(1, 1)));
            vertices.Add(new(center - right - up, normal, new Vector2(0, 1)));
            // Two triangles: top-left, top-right, bottom-right, then
            // top-left, bottom-right, bottom-left. Both clockwise from outside.
            indices.AddRange(new[] { first, (short)(first + 1), (short)(first + 2) });
            indices.AddRange(new[] { first, (short)(first + 2), (short)(first + 3) });
        }
    }
    // [/snippet:Cube]

    // [snippet:Ground]
    /// <summary>A flat square on the ground (Y = 0), from -size to size.
    /// The texture repeats once per world unit.</summary>
    public static VertexPositionNormalTexture[] Ground(float size)
    {
        var topLeft = new VertexPositionNormalTexture(
            new Vector3(-size, 0, -size), Vector3.Up, new Vector2(0, 0));
        var topRight = new VertexPositionNormalTexture(
            new Vector3(size, 0, -size), Vector3.Up, new Vector2(size, 0));
        var bottomRight = new VertexPositionNormalTexture(
            new Vector3(size, 0, size), Vector3.Up, new Vector2(size, size));
        var bottomLeft = new VertexPositionNormalTexture(
            new Vector3(-size, 0, size), Vector3.Up, new Vector2(0, size));
        // Clockwise when seen from above.
        return new[] { topLeft, topRight, bottomRight, topLeft, bottomRight, bottomLeft };
    }
    // [/snippet:Ground]
// [snippet:Cube]
}
// [/snippet:Cube]
