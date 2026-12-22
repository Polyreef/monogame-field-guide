using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace NeonSwarm;

// [snippet:Assets]
/// <summary>
/// Every asset the game uses, loaded once at startup and shared by all scenes.
/// </summary>
public class Assets
{
    public readonly Texture2D Ship, Bullet, Wanderer, Chaser, Splitter;
    public readonly Texture2D Glow, Particle, Pixel;
    public readonly SpriteFont Hud, Title, Logo;
    public readonly SoundEffect Shoot, Hit, Explosion, Lose, PowerUp, Select, Click;
    public readonly Song Music;

    public Assets(ContentManager content, GraphicsDevice device)
    {
        Ship = content.Load<Texture2D>("Neon/ship");
        Bullet = content.Load<Texture2D>("Neon/bullet");
        Wanderer = content.Load<Texture2D>("Neon/wanderer");
        Chaser = content.Load<Texture2D>("Neon/chaser");
        Splitter = content.Load<Texture2D>("Neon/splitter");
        Glow = content.Load<Texture2D>("Neon/glow");
        Particle = content.Load<Texture2D>("Neon/particle");

        Hud = content.Load<SpriteFont>("Fonts/Hud");
        Title = content.Load<SpriteFont>("Fonts/Title");
        Logo = content.Load<SpriteFont>("Fonts/Logo");    // 72 point, for the title screen

        Shoot = content.Load<SoundEffect>("Sounds/shoot");
        Hit = content.Load<SoundEffect>("Sounds/hit");
        Explosion = content.Load<SoundEffect>("Sounds/explosion");
        Lose = content.Load<SoundEffect>("Sounds/lose");
        PowerUp = content.Load<SoundEffect>("Sounds/powerup");
        Select = content.Load<SoundEffect>("Sounds/select");
        Click = content.Load<SoundEffect>("Sounds/click");
        Music = content.Load<Song>("Music/theme");

        // A single white pixel, stretched to draw lines and rectangles.
        Pixel = new Texture2D(device, 1, 1);
        Pixel.SetData(new[] { Color.White });
    }
}
// [/snippet:Assets]
