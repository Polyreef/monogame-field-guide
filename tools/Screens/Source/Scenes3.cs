// Illustrations for the "Building real games" chapters.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RenderTargets;

namespace Screens;

public partial class Game1
{
    // A small night-time level, 320x180, used by several illustrations.
    private void DrawLevel(SpriteBatch sb)
    {
        GraphicsDevice.Clear(new Color(92, 116, 178));
        sb.Begin(samplerState: SamplerState.PointClamp);
        Rectangle Tile(int i) => new Rectangle((i % 4) * 16, (i / 4) * 16, 16, 16);
        for (int x = 0; x < 320; x += 16) sb.Draw(_tiles, new Vector2(x, 164), Tile(0), Color.White);
        for (int x = 176; x < 256; x += 16) sb.Draw(_tiles, new Vector2(x, 116), Tile(2), Color.White);
        sb.Draw(_tiles, new Vector2(32, 148), Tile(5), Color.White);
        sb.Draw(_tiles, new Vector2(48, 148), Tile(5), Color.White);
        sb.Draw(_tiles, new Vector2(40, 132), Tile(5), Color.White);
        sb.Draw(_tiles, new Vector2(144, 148), Tile(6), Color.White);
        sb.Draw(_hero, new Vector2(100, 148), Color.White);
        sb.Draw(_slime, new Vector2(262, 152), new Rectangle(0, 0, 16, 12), Color.White);
        for (int i = 0; i < 3; i++) sb.Draw(_coin, new Vector2(196 + i * 16, 100), new Rectangle(0, 0, 8, 8), Color.White);
        sb.End();
    }

    private void Lighting()
    {
        var scene = new RenderTarget2D(GraphicsDevice, 320, 180);
        var result = new RenderTarget2D(GraphicsDevice, 320, 180);
        var lights = new LightMap(GraphicsDevice, 320, 180, _glow) { Ambient = new Color(40, 44, 80) };
        lights.Lights.Add(new Light { Position = new Vector2(110, 150), Radius = 95, Color = new Color(255, 180, 100) });
        lights.Lights.Add(new Light { Position = new Vector2(216, 104), Radius = 60, Color = new Color(110, 160, 255) });
        lights.Lights.Add(new Light { Position = new Vector2(270, 158), Radius = 32, Color = new Color(110, 230, 120) });
        for (int i = 0; i < 3; i++)
            lights.Lights.Add(new Light { Position = new Vector2(200 + i * 16, 104), Radius = 12, Color = new Color(255, 220, 120) });

        // 1. light map, 2. the scene, 3. the scene multiplied by the light map
        lights.Render(GraphicsDevice, _sb, Matrix.Identity);
        GraphicsDevice.SetRenderTarget(scene);
        DrawLevel(_sb);
        GraphicsDevice.SetRenderTarget(result);
        DrawLevel(_sb);
        lights.Apply(_sb, new Rectangle(0, 0, 320, 180));

        // The light map's texture, for display: render it again into its own target.
        var mapView = new RenderTarget2D(GraphicsDevice, 320, 180);
        GraphicsDevice.SetRenderTarget(mapView);
        GraphicsDevice.Clear(Color.White);
        lights.Apply(_sb, new Rectangle(0, 0, 320, 180));   // white * light map = the light map

        GraphicsDevice.SetRenderTarget(_rt);
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        Label("1. The scene, fully lit", new Vector2(20, 12), Ink);
        _sb.Draw(scene, new Rectangle(20, 42, 320, 180), Color.White);
        Label("2. The light map", new Vector2(20, 240), Ink);
        _sb.Draw(mapView, new Rectangle(20, 270, 320, 180), Color.White);
        Label("3. Scene multiplied by the light map", new Vector2(380, 12), Ink);
        _sb.Draw(result, new Rectangle(380, 42, 640, 360), Color.White);
        _sb.End();
    }
}
