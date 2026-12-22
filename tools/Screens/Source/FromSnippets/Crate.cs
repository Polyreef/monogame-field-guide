using Microsoft.Xna.Framework;

namespace Basics3D;

public class Crate
{
    public Vector3 Position;    // the middle of its bottom face, on the ground
    public float Turn;          // rotation around the vertical axis, in radians
    public float Size = 1f;

    // Scale first, then rotate, then move: the order matters.
    public Matrix World =>
        Matrix.CreateScale(Size)
        * Matrix.CreateRotationY(Turn)
        * Matrix.CreateTranslation(Position + new Vector3(0, Size / 2, 0));
}
