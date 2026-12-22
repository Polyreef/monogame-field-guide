namespace NeonSwarm;

// [snippet:Tuning]
/// <summary>
/// Every number that changes how the game plays, in one place. Lengths are in
/// units: one unit is a pixel in a 1280 x 720 window. Times are in seconds.
/// </summary>
public static class Tuning
{
    // The part of the arena you see. It's scaled to fill the window.
    public const int ViewWidth = 1280, ViewHeight = 720;
    // The arena is bigger than the view: the camera follows the ship.
    public const int ArenaWidth = 2000, ArenaHeight = 1250;

    // The ship
    public const float ShipSpeed = 430f;
    public const float ShipAcceleration = 14f;      // higher = snappier
    public const float ShipRadius = 11f;
    public const int StartingLives = 3, MaxLives = 5;
    public const float RespawnDelay = 1.2f;
    public const float RespawnShield = 2.5f;        // can't be hit after respawning
    public const float ClearRadius = 350f;          // enemies destroyed when you're hit

    // Shooting
    public const float FireInterval = 0.09f;
    public const float BulletSpeed = 1150f;
    public const float BulletRadius = 4f;
    public const float BulletSpread = 0.035f;       // random wobble, in radians
    public const float BulletPush = 60f;            // knockback on what it hits

    // Enemies
    public const float SpawnWarning = 0.9f;         // shown before they can move or hit
    public const float SpawnDistance = 380f;        // minimum distance from the ship
    public const float WandererSpeed = 110f;
    public const float ChaserSpeed = 215f;
    public const float ChaserTurn = 2.2f;           // how quickly it changes direction
    public const float SplitterSpeed = 75f;
    public const float ShardSpeed = 260f;
    public const int WandererPoints = 50, ChaserPoints = 100;
    public const int SplitterPoints = 150, ShardPoints = 25;

    // Scoring
    public const int KillsPerMultiplier = 20;       // kills for each +1
    public const int MaxMultiplier = 10;
    public const int ExtraLifeEvery = 100000;       // points
}
// [/snippet:Tuning]
