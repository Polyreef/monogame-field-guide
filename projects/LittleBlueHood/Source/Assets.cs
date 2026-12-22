using System.Linq;
using AsepriteDotNet.Aseprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using MonoGame.Aseprite;
using Tilemap = MonoGame.Extended.Tilemaps.Tilemap;

namespace LittleBlueHood;

// [snippet:Assets]
/// <summary>Every asset the game uses, loaded once at startup.</summary>
public class Assets
{
    /// <summary>The levels' files, in the order in which they're played.</summary>
    public static readonly string[] LevelNames = { "meadow", "mine", "tower" };

    public readonly Tilemap[] Levels;
    public readonly SpriteSheet Hero, Slime, Coin, Flag;
    public readonly Texture2D Platform, Glow, Panel, Pixel;
    public readonly SoundEffect Jump, CoinSound, Hit, Lose, PowerUp, Win, Click;
    public readonly Song Music;

    public Assets(ContentManager content, GraphicsDevice device)
    {
        Levels = LevelNames.Select(name => LoadLevel(content, name)).ToArray();

        Hero = LoadSheet(content, device, "hero");
        Slime = LoadSheet(content, device, "slime");
        Coin = LoadSheet(content, device, "coin");
        Flag = LoadSheet(content, device, "flag");
        Platform = content.Load<Texture2D>("Hood/platform");
        Glow = content.Load<Texture2D>("Hood/glow");
        Panel = content.Load<Texture2D>("Hood/panel");
        Pixel = new Texture2D(device, 1, 1);
        Pixel.SetData(new[] { Color.White });

        Jump = content.Load<SoundEffect>("Sounds/jump");
        CoinSound = content.Load<SoundEffect>("Sounds/coin");
        Hit = content.Load<SoundEffect>("Sounds/hit");
        Lose = content.Load<SoundEffect>("Sounds/lose");
        PowerUp = content.Load<SoundEffect>("Sounds/powerup");
        Win = content.Load<SoundEffect>("Sounds/win");
        Click = content.Load<SoundEffect>("Sounds/click");
        Music = content.Load<Song>("Music/theme");
    }

    private static Tilemap LoadLevel(ContentManager content, string name)
    {
        var map = content.Load<Tilemap>("Hood/Maps/" + name);
        // Tiled measures parallax from the middle of the view, and the library from its
        // upper left corner. Half a view makes up for that, so the backdrops are where
        // they were in the editor.
        map.ParallaxOrigin -= new Vector2(LevelView.Width, LevelView.Height) / 2f;
        return map;
    }

    private static SpriteSheet LoadSheet(ContentManager content, GraphicsDevice device,
        string name) => content.Load<AsepriteFile>("Hood/" + name)
            .CreateSpriteSheet(device, onlyVisibleLayers: true);
}
// [/snippet:Assets]
