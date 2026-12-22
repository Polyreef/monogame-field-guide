using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Performance;

public class Enemy
{
    public int Health;
    public Vector2 Position;
}

public class GarbageExamples
{
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private int _score;
    private readonly List<Enemy> _enemies = new();

    private void Before()
    {
        // [snippet:Before]
        // A new string every frame.
        _spriteBatch.DrawString(_font, $"Score: {_score}", new Vector2(8, 8), Color.White);

        // A new list, plus an enumerator and a delegate, every frame.
        List<Enemy> alive = _enemies.Where(e => e.Health > 0).ToList();
        // [/snippet:Before]
        _ = alive;
    }

    // [snippet:After]
    private readonly StringBuilder _scoreText = new();
    private int _shownScore = -1;
    private readonly List<Enemy> _alive = new();

    private void After()
    {
        // Rebuild the text only when the score changes.
        if (_score != _shownScore)
        {
            _shownScore = _score;
            _scoreText.Clear().Append("Score: ").Append(_score);
        }
        _spriteBatch.DrawString(_font, _scoreText, new Vector2(8, 8), Color.White);

        // Reuse one list, filled with a plain loop.
        _alive.Clear();
        foreach (Enemy enemy in _enemies)
            if (enemy.Health > 0)
                _alive.Add(enemy);
    }
    // [/snippet:After]

    private static void Measure(Action doSomething)
    {
        // [snippet:Measure]
        doSomething();          // once first, so one-time setup isn't counted
        long before = GC.GetAllocatedBytesForCurrentThread();
        doSomething();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Console.WriteLine($"{bytes} bytes");
        // [/snippet:Measure]
    }
}
