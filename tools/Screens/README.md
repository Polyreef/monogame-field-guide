# Screens

A MonoGame program that renders the guide's illustrations of MonoGame output, such as the sampling, blending, text, lighting, tilemap, particle, UI, physics and 3D figures in `content/img/`. It isn't part of the guide's own code.

It compiles the chapters' code straight from `snippets/` (see `Platforms/Directory.Build.props`), so each picture shows what that code really draws. The scenes use copies of the starter assets.

```bash
dotnet run --project Platforms/DesktopVK -- <scene> <output.png>
```

An unknown scene name prints the list. There are two kinds of scenes:

- `Source/Game1.cs` has a dictionary of scenes that share one game. They're in the `Scenes*.cs` files.
- `Source/Pictures.cs` has pictures that need a game of their own, often because the chapter's example is a complete game: `text-effects`, `particles`, `ui`, `tile-collision`, `physics` and `tuning`.

On the Vulkan back end, set `MG_DEFER=1` for the first kind. Without it, the picture is read back in the frame it was drawn, before Vulkan has finished, and the PNG comes out empty:

```bash
MG_DEFER=1 dotnet run --project Platforms/DesktopVK -- fonts text-fonts.png
```

After changing an example that has a picture, render the picture again and compare.
