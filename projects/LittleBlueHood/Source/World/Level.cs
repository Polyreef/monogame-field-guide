using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;

namespace LittleBlueHood;

// [snippet:Level]
/// <summary>
/// A level, everything in it, and the rules. It doesn't draw anything or make a
/// sound: it only tells others what happened, with events.
/// </summary>
public class Level
{
    private readonly RectangleF _exit;

    public Level(Tilemap map, Assets assets)
    {
        Map = map;
        Tiles = new LevelTiles(map);

        var layer = map.Layers.GetLayer<TilemapObjectLayer>("Objects");
        foreach (TilemapObject thing in layer.Objects)
        {
            switch (thing.Class)
            {
                case "PlayerStart":
                    Hero = new Hero(assets.Hero, thing.Position);
                    RespawnPoint = thing.Position;
                    break;
                case "Coin":
                    Coins.Add(thing.Position);
                    break;
                case "Checkpoint":
                    Checkpoints.Add(thing.Position);
                    break;
                case "Slime":
                    Slimes.Add(new Slime(assets.Slime, thing.Position,
                        thing.Properties.GetFloat("Speed", 25f)));
                    break;
                case "Platform":
                    var way = new Vector2(thing.Properties.GetFloat("MoveX"),
                        thing.Properties.GetFloat("MoveY"));
                    Platforms.Add(new Platform(assets.Platform, thing.Position, way,
                        thing.Properties.GetFloat("Seconds", 2f)));
                    break;
                case "Exit" when thing is TilemapRectangleObject door:
                    _exit = new RectangleF(door.Position, door.Size);
                    break;
            }
        }
        if (Hero == null)
            throw new InvalidOperationException("The map has no PlayerStart object.");
        CoinCount = Coins.Count;
    }

    public Tilemap Map { get; }
    public LevelTiles Tiles { get; }
    public Hero Hero { get; }
    public List<Slime> Slimes { get; } = new();
    public List<Platform> Platforms { get; } = new();
    public List<Vector2> Coins { get; } = new();          // the ones that are left
    public List<Vector2> Checkpoints { get; } = new();
    public Vector2 RespawnPoint { get; private set; }

    public float Time { get; private set; }
    public int CoinCount { get; }
    public int CoinsFound => CoinCount - Coins.Count;

    public event Action<Vector2> CoinTaken, SlimeSquashed, CheckpointReached, HeroDied;
    public event Action Finished;
    // [/snippet:Level]

    // [snippet:LevelUpdate]
    public void Update(float dt, HeroInput input)
    {
        Time += dt;
        foreach (Platform platform in Platforms)
            platform.Update(dt);              // before those who stand on them
        Hero.Update(this, dt, input);
        foreach (Slime slime in Slimes)
            slime.Update(this, dt);
        Slimes.RemoveAll(slime => slime.IsGone);

        if (!Hero.IsAlive)
            return;
        CollectThings();
        TouchSlimes(input);
        TouchDanger();
        if (Hero.IsAlive && Hero.Body.OnGround
            && _exit.Contains(Hero.Body.Bounds.Center))
            Finished?.Invoke();
    }

    /// <summary>Back to the last checkpoint. The clock keeps running.</summary>
    public void Respawn() => Hero.Respawn(RespawnPoint);
    // [/snippet:LevelUpdate]

    // [snippet:Collect]
    private void CollectThings()
    {
        RectangleF hero = Hero.Body.Bounds;
        for (int i = Coins.Count - 1; i >= 0; i--)
        {
            Vector2 coin = Coins[i];
            if (!hero.Intersects(new RectangleF(coin.X - 4f, coin.Y - 4f, 8f, 8f)))
                continue;
            Coins.RemoveAt(i);
            CoinTaken?.Invoke(coin);
        }

        foreach (Vector2 flag in Checkpoints)
        {
            if (flag != RespawnPoint
                && hero.Intersects(new RectangleF(flag.X - 4f, flag.Y - 16f, 8f, 16f)))
            {
                RespawnPoint = flag;
                CheckpointReached?.Invoke(flag);
            }
        }
    }
    // [/snippet:Collect]

    // [snippet:TouchSlimes]
    private void TouchSlimes(HeroInput input)
    {
        foreach (Slime slime in Slimes)
        {
            if (slime.IsSquashed || !Hero.Body.Bounds.Intersects(slime.Body.Bounds))
                continue;
            if (Hero.Body.Velocity.Y > 0f)    // falling, so it's a hit from above
            {
                slime.Squash();
                Hero.Bounce(input.JumpHeld);
                SlimeSquashed?.Invoke(slime.Body.Position);
            }
            else
            {
                KillHero();
                return;
            }
        }
    }
    // [/snippet:TouchSlimes]

    // [snippet:TouchDanger]
    private void TouchDanger()
    {
        // The points of the spikes only fill half of their tile, so use a smaller box:
        // it would feel unfair to die without touching them.
        RectangleF middle = Hero.Body.Bounds;
        middle.Inflate(-2f, -6f);
        bool fellOut = middle.Top > Map.WorldBounds.Bottom;
        if (Hero.IsAlive && (fellOut || Tiles.Find(TileKind.Deadly, middle) != null))
            KillHero();
    }

    private void KillHero()
    {
        Hero.Die();
        HeroDied?.Invoke(Hero.Body.Position);
    }
    // [/snippet:TouchDanger]
// [snippet:Level]
}
// [/snippet:Level]
