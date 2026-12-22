# Screens

A MonoGame program that renders the guide's illustrations of MonoGame output, such as the sampling, blending, text, lighting, tilemap, particle, UI and 3D figures in `content/img/`. It isn't part of the guide's own code.

The scenes use the starter assets and copies of code from `snippets/` (in `Source/FromSnippets/`), so each picture shows what the chapter's code really draws.

```bash
dotnet run --project Platforms/DesktopVK -- <scene> <output.png>
```

The scene names are the keys of the `scenes` dictionary in `Source/Game1.cs`. An unknown name prints the list.

On the Vulkan back end, set `MG_DEFER=1`. Without it, the picture is read back in the frame it was drawn, before Vulkan has finished, and the PNG comes out empty:

```bash
MG_DEFER=1 dotnet run --project Platforms/DesktopVK -- fonts text-fonts.png
```
