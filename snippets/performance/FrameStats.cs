using System;
using System.Diagnostics;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Performance;

// [snippet:FrameStats]
/// <summary>Measures every frame and shows the results in a corner of the
/// screen, updated once per second.</summary>
public class FrameStats
{
    private readonly Stopwatch _clock = new();
    private readonly StringBuilder _text = new();
    private long _allocatedBefore = -1;

    private double _thisUpdateMs;       // the updates since the last Draw

    // Totals for the current second.
    private int _frames;
    private double _updateMs, _drawMs, _worstFrameMs, _elapsed;
    private long _allocated;
    private GraphicsMetrics _graphics;

    public bool Visible = true;

    // Call first thing in Game.Update.
    public void BeginFrame()
    {
        // Everything allocated on this thread since the last frame started,
        // including this overlay and MonoGame's own work.
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        if (_allocatedBefore >= 0)
            _allocated += allocated - _allocatedBefore;
        _allocatedBefore = allocated;
        _clock.Restart();
    }

    // Call at the end of Game.Update, before Draw starts.
    public void EndUpdate()
    {
        // A sum, because a slow game runs several updates before the next Draw.
        _thisUpdateMs += _clock.Elapsed.TotalMilliseconds;
        _clock.Restart();
    }

    // Call in Game.Draw after drawing the game, before drawing this overlay.
    public void EndDraw(GraphicsDevice device, GameTime gameTime)
    {
        double drawMs = _clock.Elapsed.TotalMilliseconds;
        _updateMs += _thisUpdateMs;
        _drawMs += drawMs;
        _worstFrameMs = Math.Max(_worstFrameMs, _thisUpdateMs + drawMs);
        _thisUpdateMs = 0;
        _graphics = device.Metrics;     // draw calls and more, for this frame so far
        _frames++;

        _elapsed += gameTime.ElapsedGameTime.TotalSeconds;
        if (_elapsed >= 1.0)
            Report();
    }

    private void Report()
    {
        // StringBuilder.Append with $"..." writes the numbers straight into the
        // builder, without creating strings.
        _text.Clear();
        _text.Append($"{_frames / _elapsed:0} fps\n");
        _text.Append($"update {_updateMs / _frames:0.00} ms, ");
        _text.Append($"draw {_drawMs / _frames:0.00} ms\n");
        _text.Append($"worst frame {_worstFrameMs:0.00} ms\n");
        _text.Append($"draw calls {_graphics.DrawCount}, ");
        _text.Append($"sprites {_graphics.SpriteCount}\n");
        _text.Append($"textures {_graphics.TextureCount}, ");
        _text.Append($"render targets {_graphics.TargetCount}\n");
        _text.Append($"garbage {_allocated / _frames} bytes per frame\n");
        _text.Append($"collections {GC.CollectionCount(0)} / {GC.CollectionCount(1)}");
        _text.Append($" / {GC.CollectionCount(2)}");

        _frames = 0;
        _updateMs = _drawMs = _worstFrameMs = _elapsed = 0;
        _allocated = 0;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        if (!Visible)
            return;
        spriteBatch.Begin();
        spriteBatch.DrawString(font, _text, new Vector2(9, 9), Color.Black);
        spriteBatch.DrawString(font, _text, new Vector2(8, 8), Color.White);
        spriteBatch.End();
    }
}
// [/snippet:FrameStats]
