using System.IO;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace NeonSwarm;

// [snippet:Assets]
/// <summary>
/// Every asset the game uses, loaded once at startup and shared by all screens.
/// </summary>
public class Assets
{
    public readonly Texture2D Ship, Bullet, Wanderer, Chaser, Splitter, Glow, Particle;
    public readonly SoundEffect Shoot, Hit, Explosion, Lose, PowerUp, Select, Click;
    public readonly Song Music;

    /// <summary>For text in the arena. The UI library loads its own fonts.</summary>
    public readonly FontSystem Font;

    public Assets(ContentManager content)
    {
        Ship = content.Load<Texture2D>("Neon/ship");
        Bullet = content.Load<Texture2D>("Neon/bullet");
        Wanderer = content.Load<Texture2D>("Neon/wanderer");
        Chaser = content.Load<Texture2D>("Neon/chaser");
        Splitter = content.Load<Texture2D>("Neon/splitter");
        Glow = content.Load<Texture2D>("Neon/glow");
        Particle = content.Load<Texture2D>("Neon/particle");

        Shoot = content.Load<SoundEffect>("Sounds/shoot");
        Hit = content.Load<SoundEffect>("Sounds/hit");
        Explosion = content.Load<SoundEffect>("Sounds/explosion");
        Lose = content.Load<SoundEffect>("Sounds/lose");
        PowerUp = content.Load<SoundEffect>("Sounds/powerup");
        Select = content.Load<SoundEffect>("Sounds/select");
        Click = content.Load<SoundEffect>("Sounds/click");
        Music = content.Load<Song>("Music/theme");

        // Letters are made twice as big as they're drawn, so they're still sharp
        // when a big window or fullscreen scales the picture up.
        Font = new FontSystem(new FontSystemSettings { FontResolutionFactor = 2f });
        using Stream file = TitleContainer.OpenStream(
            Path.Combine(content.RootDirectory, "Fonts/SpaceGrotesk-Bold.ttf"));
        Font.AddFont(file);
    }
}
// [/snippet:Assets]
