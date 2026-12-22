---
title: C# for game developers
nav: C# for game developers
description: The parts of C# you need for MonoGame, from variables and classes to structs, collections, inheritance, events and lambdas, with the game-specific traps to avoid.
level: beginner
names: no
---

MonoGame games are written in **C#**, a modern, statically typed language from Microsoft. This chapter covers the parts of C# you'll use constantly in games, with a focus on the details that trip people up in game code. If you already know C#, skim the sections on [structs](#structs-and-the-copy-trap) and [removing items while looping](#removing-items-while-looping) and move on. If you've never programmed at all, read this chapter alongside a beginner course such as Microsoft's free [C# tutorials](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/), and come back to it whenever later chapters use something unfamiliar.

> [!TIP]
> You can try any snippet on this page inside your `Game1` class: put statements in `Initialize` and print results with `Console.WriteLine(...)`. Output appears in the terminal you ran the game from, or in your IDE's output window.

## Variables and types

A variable is a named box that holds a value of one **type**. C# checks types when it compiles, so many mistakes are caught before the game ever runs.

```csharp file="snippets/csharp-primer/Primer.cs" region="Variables"
```

`float` is the number type you'll use most in MonoGame: positions, speeds, angles and colours are all floats. A decimal number written in code, like `250.5`, is a `double` unless you add the `f` suffix, and C# won't silently squeeze a double into a float, so `float speed = 250.5;` is a compile error. Write `250.5f`.

### Numbers behave differently by type

```csharp file="snippets/csharp-primer/Primer.cs" region="Numbers"
```

Integer division is a classic bug in games: `int half = width / 2;` is fine, but `float ratio = 3 / 4;` gives `0`, because `3 / 4` is calculated in whole numbers before it's stored. Make one side a float: `3 / 4f`.

### Strings

```csharp file="snippets/csharp-primer/Primer.cs" region="Strings"
```

The `$"..."` form, **string interpolation**, is the easiest way to build text for a HUD or debug display. Anything inside `{ }` is evaluated, and `:0.0` after a value sets its number format.

## Making decisions and repeating

```csharp file="snippets/csharp-primer/Primer.cs" region="Flow"
```

Braces `{ }` group statements. When an `if`, `for` or `foreach` controls only one statement, the braces are optional, as in the loops above. Many teams always write them anyway, because adding a second line later without them is an easy mistake.

## Methods

A method is a named, reusable block of code. It takes **parameters** and can **return** a value.

```csharp file="snippets/csharp-primer/Primer.cs" region="Methods"
```

`Update(GameTime gameTime)` and `Draw(GameTime gameTime)` in your `Game1` are methods too. MonoGame calls them; you write their bodies.

## Classes and objects

A **class** is a blueprint; an **object** is one thing built from it. Most things in a game, such as the player, each enemy and the level, are objects.

```csharp file="snippets/csharp-primer/Primer.cs" region="Class" title="Player.cs"
```

- **Fields** hold data. By convention private fields start with an underscore.
- **Properties** look like fields from outside but can control access: `{ get; }` is read-only, `{ get; set; }` is read-write, and `=> expression` is computed on every read.
- **The constructor** has the class's name and no return type. It runs once, when the object is created with `new`.
- **`public`** members can be used from any class; **`private`** members only inside this one.

Creating and using objects:

```csharp file="snippets/csharp-primer/Primer.cs" region="ClassUse"
```

Variables of a class type hold a **reference** (an arrow pointing at the object), not the object itself. Copying the variable copies the arrow, so both names point at the same player.

## Structs and the copy trap

Some types are **structs** instead of classes. MonoGame's most common types are structs: `Vector2`, `Vector3`, `Point`, `Rectangle`, `Color`, `Matrix` and `GameTime`'s `TimeSpan` values. Structs are **values**: assigning one copies the whole thing.

```csharp file="snippets/csharp-primer/Primer.cs" region="Structs"
```

That's usually what you want: positions are values, like numbers. But it creates a trap you will hit sooner or later:

```csharp
List<Vector2> points = ...;
points[0].X = 5;          // error CS1612: Cannot modify the return value of
                          // 'List<Vector2>.this[int]' because it is not a variable

player.Position.X = 5;    // error CS1612 too, if Position is a property
```

Reading `points[0]` or a property gives you a **copy** of the struct, and changing a temporary copy would do nothing, so the compiler stops you. The fixes:

```csharp file="snippets/csharp-primer/Primer.cs" region="StructFix"
```

- Assign a whole new value: `player.Position = new Vector2(5, player.Position.Y);` or `player.Position += new Vector2(5, 0);`.
- Make `Position` a public **field** instead of a property when the object is a class, as in `Bullet` above. Game code often does this for simple data.
- For a list of structs, copy the item out, change it and write it back, as in `MovePoints`.

> [!NOTE]
> Why does MonoGame use structs at all? Because creating a class object allocates memory that the **garbage collector** must later clean up, and cleaning up thousands of short-lived objects every second can cause visible stutters. Structs live inline and need no cleanup. You'll write millions of `Vector2` calculations; as structs, they're free.

## Collections

```csharp file="snippets/csharp-primer/Primer.cs" region="Collections"
```

| Type | Use it for |
|---|---|
| `T[]` (array) | A fixed number of items: a tile grid, a palette, high-score slots. |
| `List<T>` | A changing number of items: enemies, bullets, pickups. The workhorse. |
| `Dictionary<TKey, TValue>` | Looking things up by name or ID: textures by name, items by ID. |
| `Queue<T>`, `Stack<T>` | First-in-first-out and last-in-first-out: event queues, undo, object pools. |
| `HashSet<T>` | Fast "is this in the set?" checks with no duplicates. |

### Removing items while looping

You can't add or remove items from a list inside a `foreach` over that same list: C# throws `InvalidOperationException: Collection was modified`. Games remove things constantly (dead enemies, spent bullets), so learn these two patterns:

```csharp file="snippets/csharp-primer/Primer.cs" region="RemoveBackwards"
```

Walking **backwards** works because removing item `i` only shifts the items after it, which you've already visited.

## Enums and switch

An **enum** gives names to a fixed set of choices. Game states are the classic example:

```csharp file="snippets/csharp-primer/Primer.cs" region="Enum" title="GameState.cs"
```

```csharp file="snippets/csharp-primer/Primer.cs" region="Switch"
```

## Inheritance

A class can **inherit** from another and get all its members. Your `Game1` inherits from MonoGame's `Game` class and **overrides** the methods it wants to change. You can use the same tool for your own types:

```csharp file="snippets/csharp-primer/Primer.cs" region="Inheritance"
```

- **`abstract`** classes can't be created directly (no `new Enemy()`), and **abstract** methods must be implemented by each subclass.
- **`virtual`** methods have a default implementation that subclasses may **override**.
- **`base.Method()`** calls the parent's version. That's why the template calls `base.Update(gameTime)`: `Game`'s own `Update` does work too.
- A `List<Enemy>` can hold slimes and knights together. Calling `enemy.Update(dt)` runs the right version for each one.

Inheritance is great for a few levels of "is a" relationships. Deep hierarchies (`FlyingFireArmouredSlime : FireArmouredSlime : ArmouredSlime : ...`) become hard to change; the [architecture chapter](architecture.html) shows alternatives.

## Interfaces

```csharp file="snippets/csharp-primer/Primer.cs" region="Interface"
```

An interface describes what something can do without saying how. A class can inherit from only one base class but implement many interfaces, which makes interfaces the better tool for capabilities like `IDamageable`, `IUpdatable` or `IDrawable`.

## Static members and constants

```csharp file="snippets/csharp-primer/Primer.cs" region="Static"
```

**Static** members belong to the class itself, not to any object, so there's exactly one of each. They're handy for constants and settings. Be careful with static *state* that changes during play: it's shared by everything and easy to forget to reset when the player starts a new game.

### Extension methods

A static class can also add methods to a type that somebody else wrote. The word `this` before the first parameter makes a method an **extension method**:

```csharp file="snippets/csharp-primer/Primer.cs" region="Extension"
```

Libraries use them a lot: `_spriteBatch.FillRectangle(...)` looks like a part of MonoGame, but it comes from [MonoGame.Extended](first-project.html#adding-a-library). An extension method only works in files that have the `using` line for its namespace. If that line is missing, you get `error CS1061`, which says that the type "does not contain a definition for" the method.

## Null

A reference-type variable can hold `null`, meaning "no object". Using a null reference throws the most common exception in C#, `NullReferenceException`. In MonoGame you'll usually meet it when you use a texture or sound before `LoadContent` has loaded it.

```csharp file="snippets/csharp-primer/Primer.cs" region="Null"
```

## Lambdas, delegates and events

A **lambda** is a small function written inline. A variable that holds a function has a **delegate** type, such as `Action<T>` (returns nothing) or `Func<T, TResult>` (returns a value). An **event** lets an object announce that something happened, to any code that subscribed.

```csharp file="snippets/csharp-primer/Primer.cs" region="Events" title="Bomb.cs (excerpt)"
```

```csharp file="snippets/csharp-primer/Primer.cs" region="Lambdas"
```

Events keep systems separate: the bomb doesn't need to know that the camera shakes, the sound system plays a boom and the score goes up. Each of those systems subscribes to `Exploded` on its own. MonoGame itself uses events such as `Window.ClientSizeChanged` and `Window.TextInput`.

## Generics

You've already used generics: `List<Enemy>` is the generic `List<T>` with `T` set to `Enemy`. You can write your own:

```csharp file="snippets/csharp-primer/Primer.cs" region="Generics"
```

`where T : new()` is a **constraint**: it promises the compiler that `T` has a parameterless constructor, so `new T()` is allowed.

## A few more handy features

```csharp file="snippets/csharp-primer/Primer.cs" region="Tuples"
```

```csharp file="snippets/csharp-primer/Primer.cs" region="Record"
```

Other things you'll see in this guide:

- **`namespace`** and **`using`**: namespaces group types (`Microsoft.Xna.Framework.Graphics`), and a `using` line at the top of a file lets you skip the namespace when naming a type. The template uses file-scoped namespaces (`namespace HelloMonoGame;`), which apply to the whole file.
- **`readonly`** fields can only be set in the constructor, which prevents accidental changes.
- **`out` parameters** return extra values, as in `prices.TryGetValue("sword", out int cost)`.
- **`is`** tests a type and gives you a typed variable at the same time: `if (thing is Slime slime) ...`.
- **`?:`** (the ternary operator) picks between two values: `int shown = lives > 0 ? lives : 0;`.

## Garbage and the game loop

C# frees memory automatically with a **garbage collector** (GC). It's fast, but when it runs it can pause your game briefly. Code in `Update` and `Draw` runs 60 or more times a second, so small allocations there add up quickly. You don't need to obsess over this while learning, but build these habits early:

- Load textures, sounds and fonts once in `LoadContent`, never in `Update` or `Draw`.
- Create lists once and reuse them (call `Clear()`), instead of `new List<T>()` every frame.
- Prefer structs such as `Vector2` and `Rectangle` for small values that you create constantly.
- Avoid building new strings every frame for text that rarely changes; rebuild the string only when the value it shows changes.

The [performance chapter](performance.html) shows how to measure allocations and fix the ones that matter.

## Exercises

1. Write a method `static float Average(List<float> values)` that returns the average, or `0` for an empty list.
2. Create a `Coin` class with a `Vector2 Position` field and a `bool Collected` field. Make a `List<Coin>` with five coins, mark two as collected, then remove the collected ones using both patterns from [Removing items while looping](#removing-items-while-looping).
3. Predict what this prints, then check: `Vector2 a = new Vector2(3, 4); Vector2 b = a; b.Y = 0; Console.WriteLine(a);`
4. Add a `Bat` enemy that overrides `Update` to move up and down with `MathF.Sin`, and an `IDamageable` implementation for `Player`.
5. Give the `Player` class an `event Action Died` and raise it from `TakeDamage` when health reaches zero. Subscribe from `Game1` and print a message.
