using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Tilemaps;

namespace Screens;

public partial class Game1
{
    private static readonly string[] Level1 =
    {
        "....................",
        "....................",
        "....................",
        "..............C.....",
        "...........BBBBB....",
        "....................",
        ".....PPPP...........",
        "..@.................",
        ".............CC.....",
        "GGGGGG..GGGGGGGGGGGG",
        "DDDDDD^^DDDDDDDDDDDD",
    };

    private TileMap BuildLevel1()
    {
        var legend = new Dictionary<char, int> { ['G'] = 0, ['D'] = 1, ['B'] = 2, ['S'] = 3, ['P'] = 4, ['C'] = 5, ['^'] = 6 };
        var map = new TileMap(_tiles, 20, Level1.Length);
        for (int r = 0; r < Level1.Length; r++)
            for (int c = 0; c < Level1[r].Length; c++)
                if (legend.TryGetValue(Level1[r][c], out int t)) map.SetTile(c, r, t);
        foreach (int s in new[] { 0, 1, 2, 3, 5 }) map.SetSolid(s);
        return map;
    }

    private void Tileset()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        float s = 6f;
        var at = new Vector2(30, 20);
        _sb.Draw(_tiles, at, null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        string[] names = { "grass", "dirt", "brick", "stone", "plank", "crate", "spikes", "(empty)" };
        for (int i = 0; i < 8; i++)
        {
            var r = new Rectangle((int)(at.X + (i % 4) * 16 * s), (int)(at.Y + (i / 4) * 16 * s), (int)(16 * s), (int)(16 * s));
            Frame(r, new Color(100, 149, 237), 2);
            Rect(new Rectangle(r.X + 4, r.Y + 4, 22, 26), Ink);
            Label($"{i}", new Vector2(r.X + 9, r.Y + 6), Color.White);
            Label(names[i], new Vector2(470, 22 + i * 28), Ink);
            Label($"{i}", new Vector2(440, 22 + i * 28), new Color(200, 70, 50));
        }
        _sb.End();
    }

    private void TileCollision()
    {
        var map = BuildLevel1();
        GraphicsDevice.Clear(new Color(100, 149, 237));
        const float S = 3f;
        _sb.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(S));
        map.Draw(_sb, map.Bounds);
        var player = new Vector2(186, 112);            // jumping towards the crates
        _sb.Draw(_heroJump, player, Color.White);
        _sb.End();

        var hitbox = new Rectangle((int)player.X + 3, (int)player.Y + 2, 10, 14);
        var next = hitbox; next.Offset(2, 5);
        var area = Rectangle.Union(hitbox, next); area.Inflate(16, 16);
        var solids = new List<Rectangle>();
        map.GetSolidsAround(area, solids);

        Rectangle Scaled(Rectangle r) => new Rectangle((int)(r.X * S), (int)(r.Y * S), (int)(r.Width * S), (int)(r.Height * S));
        _sb.Begin();
        foreach (var r in solids) Frame(Scaled(r), Color.Tomato, 4);
        Frame(Scaled(area), Color.White, 2);
        Frame(Scaled(hitbox), Color.Yellow, 2);
        int total = 0;
        for (int r = 0; r < map.Rows; r++) for (int c = 0; c < map.Columns; c++) if (map.IsSolid(c, r)) total++;
        Rect(new Rectangle(16, 16, 610, 70), new Color(15, 18, 32) * 0.8f);
        string[] words = { "no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten" };
        string count = solids.Count < words.Length ? words[solids.Count] : solids.Count.ToString();
        Label($"Checked: {count} solid tiles near the player", new Vector2(30, 24), Color.White);
        Label($"Skipped: the other {total - solids.Count} solid tiles in the level", new Vector2(30, 52), new Color(200, 210, 240));
        _sb.End();
    }
}


public partial class Game1
{
    private void ParticlePresets()
    {
        var panels = new (string Name, ParticleExamples.ParticleSettings S, Action<ParticleExamples.ParticleEmitter> Run)[]
        {
            ("Fire", ParticleExamples.Effects.Fire, e => { e.Emitting = true; for (int i = 0; i < 120; i++) e.Update(1 / 60f); }),
            ("Smoke", ParticleExamples.Effects.Smoke, e => { e.Emitting = true; for (int i = 0; i < 240; i++) e.Update(1 / 60f); }),
            ("Explosion", ParticleExamples.Effects.Explosion, e => { e.Burst(90); for (int i = 0; i < 16; i++) e.Update(1 / 60f); }),
            ("Sparks", ParticleExamples.Effects.Sparks, e => { e.Burst(45); for (int i = 0; i < 14; i++) e.Update(1 / 60f); }),
        };
        GraphicsDevice.Clear(Paper);
        const int W = 250, H = 230, Gap = 10;
        for (int k = 0; k < panels.Length; k++)
        {
            var area = new Rectangle(Gap + k * (W + Gap), Gap, W, H);
            var emitter = new ParticleExamples.ParticleEmitter(_glow, panels[k].S, 2000);
            emitter.Position = k switch
            {
                0 => new Vector2(area.Center.X, area.Bottom - 40),
                1 => new Vector2(area.Center.X, area.Bottom - 30),
                3 => new Vector2(area.Center.X, area.Bottom - 50),
                _ => new Vector2(area.Center.X, area.Center.Y + 10),
            };
            panels[k].Run(emitter);
            _sb.Begin();
            Rect(area, new Color(15, 18, 32));
            _sb.End();
            GraphicsDevice.ScissorRectangle = area;
            _sb.Begin(blendState: BlendState.AlphaBlend, rasterizerState: new RasterizerState { ScissorTestEnable = true });
            emitter.Draw(_sb);
            _sb.End();
            _sb.Begin();
            Label(panels[k].Name, new Vector2(area.X + 12, area.Y + 8), Color.White);
            Label($"{emitter.Count} particles", new Vector2(area.X + 12, area.Bottom - 26), new Color(170, 180, 210));
            _sb.End();
        }
    }
}
