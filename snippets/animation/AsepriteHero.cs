// [snippet:Aseprite]
using AsepriteDotNet.Aseprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Aseprite;

public class AsepriteHero
{
    private readonly AnimatedSprite _idle, _run, _jump;
    private AnimatedSprite _current;

    public Vector2 Position, Velocity;
    public bool OnGround = true, FacingLeft;

    public AsepriteHero(ContentManager content, GraphicsDevice graphicsDevice)
    {
        var file = content.Load<AsepriteFile>("Aseprite/hero");
        SpriteSheet sheet = file.CreateSpriteSheet(graphicsDevice,
            onlyVisibleLayers: true);

        // One animated sprite for each tag in the file.
        _idle = sheet.CreateAnimatedSprite("Idle");
        _run = sheet.CreateAnimatedSprite("Run");
        _jump = sheet.CreateAnimatedSprite("Jump");
        foreach (AnimatedSprite sprite in new[] { _idle, _run, _jump })
            sprite.Origin = new Vector2(8f, 16f);

        _current = _idle;
        _current.Play();
    }

    private void Switch(AnimatedSprite next)
    {
        if (_current == next) return;
        _current.Stop();
        _current = next;
        _current.Play();                      // starts from the first frame
    }

    public void Update(GameTime gameTime)
    {
        if (!OnGround) Switch(_jump);
        else if (Velocity.X != 0f) Switch(_run);
        else Switch(_idle);

        if (Velocity.X != 0f) FacingLeft = Velocity.X < 0f;
        _current.FlipHorizontally = FacingLeft;
        _current.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch) => _current.Draw(spriteBatch, Position);
}
// [/snippet:Aseprite]
