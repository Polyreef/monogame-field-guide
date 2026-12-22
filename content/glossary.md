---
title: Glossary
nav: Glossary
description: Short explanations of the terms used in MonoGame and in this guide, from additive blending to XNB, each with a link to the section that explains it in depth.
---

For the code that goes with these words, see the [cheat sheet](cheat-sheet.html).

## A

**Action.** Something the player wants to do, such as *jump* or *pause*, as opposed to the key or button that does it. Code that reads actions instead of keys makes rebinding and supporting several devices easy. See [Actions, not keys](input.html#actions-not-keys).

**Additive blending.** Blending that adds a sprite's colour to what's already drawn, so overlapping sprites get brighter instead of covering each other. Used for light, fire, sparks and glows. See [Transparency and blend states](drawing-sprites.html#transparency-and-blend-states).

**Allocation.** Creating an object in memory, usually with `new`. Objects of a class are later cleaned up by the garbage collector, so allocating in code that runs every frame causes small stutters over time. See [Garbage](performance.html#garbage).

**Alpha.** A colour's opacity: 0 is fully transparent and 255 (or 1.0) fully opaque.

**Anchor.** In UI layout, the point of the screen that an element's position is measured from, such as the top-right corner, so the element stays in place at any screen size. See [Layout with anchors](ui.html#layout-with-anchors).

**AOT (ahead-of-time compilation).** Compiling a program to machine code before it ships, instead of while it runs. With *Native AOT*, a game starts faster and is much smaller. See [Native AOT](publishing.html#native-aot).

**Aspect ratio.** A screen's or image's width divided by its height, such as 16:9.

**Atlas.** One large texture that holds many smaller images, so different sprites can be drawn without switching textures, in fewer draw calls. Also called a *texture atlas*. See [Draw calls and batching](performance.html#draw-calls-and-batching).

## B

**Back buffer.** The hidden image the game draws each frame. When drawing is finished, it's shown in the window all at once, so players never see a half-drawn frame. See [The back buffer](window-and-graphics.html#the-back-buffer).

**BasicEffect.** MonoGame's built-in shader for 3D, with lighting, fog, textures and vertex colours. See [3D basics](3d-basics.html).

**Batch.** A group of sprites that the graphics card draws in one go. SpriteBatch collects the sprites between `Begin` and `End` and sends them in as few batches as it can. See *draw call*.

**Blend state.** The setting that decides how a pixel being drawn combines with the colour already there: covering it, mixing with it or adding to it. See [Transparency and blend states](drawing-sprites.html#transparency-and-blend-states).

**Body.** An object in a physics engine: it has a position, a speed and one or more shapes, and the engine moves it. See [A world, in meters](physics.html#a-world-in-meters).

**Bone.** A part of a 3D model with its own transform, such as a wheel or an arm. Moving a bone moves the meshes attached to it. See [Bones, meshes and parts](3d-models.html#bones-meshes-and-parts).

**Bounding box.** The smallest rectangle, or box in 3D, that contains an object. Testing bounding boxes is a cheap first check for collisions and visibility. A *bounding sphere* does the same job with a circle or ball.

**Breakpoint.** A mark on a line of code where the debugger pauses the running game, so you can look at the values of variables. See [The debugger](debugging.html#the-debugger).

**Build rule.** A line in the Content Builder that says which asset files are built, copied or left out, and with which settings. See [Writing build rules](content-pipeline.html#writing-build-rules).

## C

**Camera.** In 2D, a transform matrix passed to `SpriteBatch.Begin`, which decides which part of the world appears on screen, and how zoomed and rotated. In 3D, the view and projection matrices. See [Cameras](camera.html).

**Checkpoint.** A place in a level where the player starts again after a mistake.

**Component.** A reusable piece of behaviour or data attached to a game object, such as *health* or *follows the player*. Building objects from components instead of deep class hierarchies is called *composition*. See [Components](architecture.html#components). MonoGame also has its own `GameComponent` class, described in [Game components and services](game-loop.html#game-components-and-services).

**Content Builder.** The small program in a project's `Content/` folder that turns the files in `Content/Assets` into files the game can load, during every build. Its rules are C# code in `Content/Builder/Builder.cs`. It has been the recommended way to build content since MonoGame 3.8.6. See [The content pipeline](content-pipeline.html).

**Content pipeline.** The process that turns source assets, such as PNG images and WAV sounds, into the optimised `.xnb` files the game loads with `Content.Load`. See [The content pipeline](content-pipeline.html).

**ContentManager.** The class behind a game's `Content` property, which loads built assets and keeps one copy of each, so loading the same name twice returns the same object. See [Loading content at runtime](content-pipeline.html#loading-content-at-runtime).

**Coyote time.** The moment after running off a ledge in which a jump still works. Named after the cartoon coyote who only falls once he notices. See [Responsive controls](game-feel.html#responsive-controls).

**Culling.** Skipping what won't be seen: objects outside the camera's view, or 3D triangles that face away from it. See [Drawing only what's visible](camera.html#drawing-only-whats-visible) and [Winding order and culling](3d-basics.html#winding-order-and-culling).

## D

**Dead zone.** For gamepads, a small range around a stick's centre that counts as zero, so a stick that doesn't rest exactly in the middle doesn't move anything; see [Dead zones](input.html#dead-zones). For cameras, an area in the middle of the screen where the player can move without the camera following; see [Following the player](camera.html#following-the-player).

**Delta time.** The time since the last update, from `gameTime.ElapsedGameTime`. Multiplying speeds by it makes movement the same at any frame rate. See [Delta time](game-loop.html#delta-time-moving-at-the-same-speed-everywhere).

**Depth buffer.** A hidden image that stores how far away each drawn pixel is, so that in 3D nearer objects hide farther ones whatever order they're drawn in. See [The depth buffer](3d-basics.html#the-depth-buffer).

**DesktopGL, DesktopVK, WindowsDX, WindowsDX12.** MonoGame's desktop platforms: OpenGL and Vulkan, which run on Windows, macOS and Linux, and DirectX 11 and DirectX 12, which run on Windows. See [Choose your platforms](first-project.html#choose-your-platforms).

**Draw call.** One request to the graphics card to draw something. Each one has a cost, so drawing many sprites in a few draw calls is much faster than in many. In a SpriteBatch, a change of texture starts a new draw call. See [Draw calls and batching](performance.html#draw-calls-and-batching).

## E

**Easing.** A curve that shapes how a value moves from its start to its end: starting slowly and speeding up, overshooting and settling, and so on, instead of moving at a constant rate. See [Tweening](animation.html#tweening-from-a-to-b-over-time).

**ECS (entity component system).** A way to structure a game in which entities are just ID numbers, components are plain data, and *systems* process every entity that has certain components. Fast for very large numbers of objects. See [Entity component systems](architecture.html#entity-component-systems).

**Effect.** MonoGame's name for a shader together with its settings, loaded from a compiled `.fx` file. See [Shaders](shaders.html).

**Emitter.** The part of a particle system that creates particles at a position, with settings such as their speed, colour and lifetime. See [Your first effect](particles.html#the-settings).

**Entity.** A thing in the game's world: a player, an enemy, a bullet. See *ECS*.

**Exception.** An error that stops the current code, such as using an object that was never created. Unless it's caught, it ends the game with a message and a *stack trace*. See [Reading an exception](debugging.html#reading-an-exception).

## F

**Fixed time step.** Calling `Update` at a steady rate, by default 60 times a second, whatever the display does. MonoGame's default. See [The fixed time step](game-loop.html#the-fixed-time-step-the-default).

**FNA.** A separate, accuracy-focused reimplementation of XNA 4.0, popular for porting existing XNA games. See [Relatives: XNA, FNA and KNI](introduction.html#relatives-xna-fna-and-kni).

**Frame.** One pass through the game loop, which updates the world and draws one picture of it. *Frame rate*, or *FPS*, is the number of frames shown per second.

**Frustum.** The shape of the space a 3D camera can see: a pyramid with its top cut off. Objects completely outside it can be skipped. See [Skipping what the camera can't see](3d-models.html#skipping-what-the-camera-cant-see).

## G

**Game feel.** How it feels to play: how quickly controls respond, and how strongly the game answers the player's actions with movement, sound and effects. See [Game feel](game-feel.html).

**Game loop.** The loop that runs a game: read input, update the world, draw it, and repeat until the game exits. MonoGame runs the loop and calls your `Update` and `Draw`. See [The game loop](game-loop.html).

**Garbage collection.** .NET's automatic freeing of objects that are no longer used. It can pause the game briefly, which is why games avoid creating garbage every frame. See [Garbage](performance.html#garbage).

**GraphicsDevice.** The object that talks to the graphics card: it clears the screen, creates textures and render targets, and draws. **GraphicsDeviceManager** creates it and manages the window's size, fullscreen and vsync. See [The two graphics objects](window-and-graphics.html#the-two-graphics-objects).

## H

**Hitbox.** The shape used to test collisions, often a little smaller than the sprite so near misses look like misses. See [Hitboxes](collision.html#hitboxes).

**Hitstop.** Freezing the action for a moment, around 0.03 to 0.1 seconds, when a hit lands, which gives it weight. See [Hitstop and slow motion](game-feel.html#hitstop-and-slow-motion).

**HLSL.** High-Level Shading Language, the C-like language MonoGame's shaders are written in. See [Shaders](shaders.html).

**Hot reload.** Applying changes to code while the game runs, without restarting it, for example with `dotnet watch`. See [Hot reload](debugging.html#hot-reload).

## I

**Immediate-mode UI.** A way to write menus in which each frame describes the whole interface again, as with Dear ImGui. Quick to write, and common for debug panels. See [Changing values while the game runs](debugging.html#changing-values-while-the-game-runs).

**Importer.** The first step of the content pipeline for an asset: it reads the source file. A **processor** then turns the result into the game's format, a **writer** saves it in an `.xnb` file, and a **reader** loads it in the game. See [Content extensions](content-extensions.html).

**Index buffer.** A list of numbers on the graphics card that say which vertices make up each triangle, so that corners shared by several triangles are stored once. See [Vertices and indices](3d-basics.html#vertices-and-indices-a-cube).

## J

**Joint.** A connection between two bodies in a physics engine, such as a hinge or a rope. See [Joints](physics.html#joints).

**Jump buffering.** Remembering a jump that was pressed a moment too early, and doing it when the player lands. See [Responsive controls](game-feel.html#responsive-controls).

## K

**Kerning.** Moving certain pairs of letters, such as *AV*, closer together so that text looks even.

**KNI.** A fork of MonoGame that adds a web browser target, using Blazor and WebGL, among other changes. See [The web](mobile-console-web.html#the-web).

## L

**Layer depth.** A number from 0 to 1 passed to `SpriteBatch.Draw`, used to order sprites when `Begin` sorts them with `BackToFront` or `FrontToBack`. See [Draw order](drawing-sprites.html#draw-order).

**Lerp.** Linear interpolation: blending between two values by a fraction, so `MathHelper.Lerp(0, 10, 0.5f)` is 5. See [Maths for games](math.html).

**Letterboxing.** Black bars around a picture whose shape doesn't match the window. See [Resolution independence](render-targets.html#resolution-independence).

## M

**Matrix.** A grid of 16 numbers that describes a transform, such as a move, a rotation, a scale or all of them combined. Cameras and 3D graphics are built on them. See [Matrices](math.html#matrices).

**MGCB.** The older form of MonoGame's content builder: `.mgcb` project files, edited with the MGCB Editor. You'll still find it in older projects and tutorials. See [The legacy MGCB tools](content-pipeline.html#the-legacy-mgcb-tools).

**Mipmaps.** Smaller copies of a texture, made in advance, which the graphics card uses when the texture is drawn small, so it doesn't shimmer. See [Processor settings](content-pipeline.html#processor-settings).

**Mod.** A change or an addition to a finished game, made by its players. See [Write mods in C#](projects-to-explore.html#modding).

**Modifier.** In MonoGame.Extended's particle system, a rule that changes particles while they live, such as gravity or fading out. See [Modifiers](particles.html#modifiers-what-happens-to-it-later).

**Multisampling.** Smoothing the jagged edges of shapes by sampling each pixel at several points. See [Multisampling](window-and-graphics.html#multisampling).

## N

**Nine-slice.** Splitting a panel's image into nine parts, so it can be stretched to any size while its corners stay sharp. See [Nine-slice panels](ui.html#nine-slice-panels).

**Normal.** The direction a surface faces. 3D lighting needs it to know how much light a surface receives. See [Lighting and fog](3d-basics.html#lighting-and-fog).

**Normalize.** To scale a vector to a length of 1, keeping its direction. See [Direction and distance](math.html#direction-and-distance).

**NuGet.** The package manager for .NET. MonoGame and the libraries around it are NuGet packages. See [Adding a library](first-project.html#adding-a-library).

## O

**Object pool.** A set of objects that are reused instead of being created and thrown away, which avoids garbage. See [Object pools](performance.html#object-pools).

**One-way platform.** A platform that's only solid from above, so you can jump up through it and land on it. See [Little Blue Hood](platformer-1.html).

**Origin.** The point of a sprite, measured in its own pixels, that's placed at the drawing position and that the sprite rotates and scales around. See [Origin](drawing-sprites.html#origin-the-point-everything-happens-around).

**Overlay.** A screen drawn on top of another, such as a pause menu over the paused game. See [The screen manager](architecture.html#a-scene-manager).

## P

**Parallax.** Moving background layers more slowly than the foreground as the camera moves, which suggests depth. See [Parallax backgrounds](camera.html#parallax-backgrounds).

**Particle.** A small, short-lived image. Many of them together make smoke, sparks, explosions or rain. See [Particles](particles.html).

**Pixel shader.** A small program that runs on the graphics card for every pixel drawn and decides its colour. See [How a pixel shader works](shaders.html#how-a-pixel-shader-works).

**Point sampling.** Reading a texture's nearest pixel without blending it with its neighbours, which keeps scaled-up pixel art sharp: `SamplerState.PointClamp`. See [Crisp pixel art](drawing-sprites.html#crisp-pixel-art).

**Post-processing.** Effects applied to the whole finished picture, such as blur, bloom or colour changes, by drawing the scene into a render target first. See [Post-processing](render-targets.html#post-processing).

**Premultiplied alpha.** Storing colours already multiplied by their alpha. The content pipeline premultiplies textures, which is why a sprite is faded with `Color.White * 0.5f`. See [Transparency and blend states](drawing-sprites.html#transparency-and-blend-states).

**Profiler.** A tool that measures where a program spends its time or allocates its memory. See [Profilers](performance.html#profilers).

**Projection matrix.** The matrix that turns 3D positions into positions on the screen, with or without perspective. See [Three matrices](3d-basics.html#three-matrices).

## R

**Radians.** The unit MonoGame uses for angles. A full turn is 2π, about 6.28; `MathHelper.ToRadians` converts from degrees. See [Angles in screen coordinates](math.html#angles-in-screen-coordinates).

**Render target.** A texture you draw into instead of the screen, and then use like any other texture. See [Render targets](render-targets.html).

**Resolution independence.** Making a game look right at any window size, usually by drawing it at a fixed *virtual resolution* and scaling the result. See [Resolution independence](render-targets.html#resolution-independence).

**Runtime identifier.** The name of the operating system and processor a build is for, such as `win-x64` or `osx-arm64`. See [Self-contained publishing](publishing.html#self-contained-publishing).

## S

**Sampler state.** How a texture is read when it's drawn larger or smaller than its size, or beyond its edges: smooth or sharp, clamped or repeating. See [Crisp pixel art](drawing-sprites.html#crisp-pixel-art).

**Screen.** One self-contained part of a game, such as the title, a level or the pause menu, with its own update and drawing. A *screen manager* switches between them. Other frameworks call it a *scene* or a *state*. See [Screens](architecture.html#scenes).

**Screen shake.** Moving the camera briefly and randomly to make an impact feel strong. See [Screen shake](game-feel.html#screen-shake).

**Self-contained.** Published together with the .NET runtime, so players don't need to install anything to run the game. See [Self-contained publishing](publishing.html#self-contained-publishing).

**Sensor.** A shape in a physics engine that reports what touches it, but doesn't stop anything, such as a finish line or a pickup. See [Sensors](physics.html#sensors).

**Shader.** A program that runs on the graphics card. See *pixel shader*, *vertex shader* and *effect*.

**Source rectangle.** The part of a texture to draw, such as one frame of a sprite sheet. See [Sprite sheets and source rectangles](drawing-sprites.html#sprite-sheets-and-source-rectangles).

**Spatial hash.** A grid that sorts objects by the cells they touch, so collision checks only compare objects that are near each other. See [Spatial hashing](collision.html#many-objects-spatial-hashing).

**Sprite.** A 2D image drawn in a game, such as a character, a bullet or a tile.

**Sprite sheet.** One image that holds several sprites or animation frames, usually in a grid. See [Frame animation from a sprite sheet](animation.html#frame-animation-from-a-sprite-sheet).

**SpriteBatch.** MonoGame's class for drawing 2D images and text efficiently, by collecting them into batches. See [Drawing sprites](drawing-sprites.html).

**SpriteFont.** A font built by the content pipeline into a texture of characters, and drawn with `DrawString`. See [Text and fonts](text.html).

**Stack trace.** The list of method calls that led to an exception, most recent first. Its top lines show where the error happened. See [Reading an exception](debugging.html#reading-an-exception).

**Struct.** A value type in C#: assigning or passing it makes a copy. `Vector2`, `Rectangle` and `Color` are structs. See [Structs and the copy trap](csharp-primer.html#structs-and-the-copy-trap).

## T

**Texture.** An image loaded onto the graphics card, `Texture2D` in MonoGame. See [Textures and the SpriteBatch](drawing-sprites.html#textures-and-the-spritebatch).

**Tiled.** A free editor for tilemaps. MonoGame.Extended loads its maps. See [Making a map in Tiled](tilemaps.html#maps-made-in-tiled).

**Tilemap.** A level built from a grid of small images, the *tiles*, which are cut from one image, the *tileset*. See [Tilemaps](tilemaps.html).

**Trauma.** A number from 0 to 1 that drives screen shake. Hits add to it, it fades over time, and the shake grows with its square. See [Screen shake](game-feel.html#screen-shake).

**Tunnelling.** A fast object passing through another between two frames, without the two ever overlapping in any frame. See [Tunnelling](collision.html#tunnelling).

**Tweening.** Animating a value from a start to an end over a set time, often with easing. See [Tweening](animation.html#tweening-from-a-to-b-over-time).

## V

**Vector.** Two or three numbers that describe a position, direction, velocity or size: `Vector2` or `Vector3`. See [Vectors](math.html#vectors).

**Vertex.** A corner of a triangle, with a position and often more data, such as a colour, texture coordinates or a normal. See [Your first triangle](3d-basics.html#your-first-triangle). A **vertex buffer** stores vertices on the graphics card; see [Vertices and indices](3d-basics.html#vertices-and-indices-a-cube).

**Vertex shader.** A program on the graphics card that runs for every vertex and decides where it appears on the screen. See [Shaders](shaders.html).

**View matrix.** The matrix that describes where a 3D camera is and which way it looks. See [Three matrices](3d-basics.html#three-matrices).

**Viewport.** The rectangle of the screen, or of a render target, that's being drawn to. See [Drawing: viewport, clear and colour](window-and-graphics.html#drawing-viewport-clear-and-colour).

**Viewport adapter.** A helper of MonoGame.Extended that fits a game of a fixed size into any window, for example with black bars. See [One view for every window size](camera.html#one-view-for-every-window-size).

**Virtual resolution.** The fixed size a game is designed and drawn at, which is then scaled to fit the real window. See [Resolution independence](render-targets.html#resolution-independence).

**Vsync.** Vertical sync: waiting for the monitor to finish showing one picture before showing the next. It prevents tearing and limits the frame rate to the monitor's refresh rate. See [Vsync and frame rate](window-and-graphics.html#vsync-and-frame-rate).

## W

**WebGL2.** The standard for drawing in web browsers, and the name of MonoGame's web platform, which is in preview. See [The web](mobile-console-web.html#the-web).

**Winding order.** The order of a triangle's corners, clockwise or counter-clockwise as the camera sees them, which decides which side is its front. See [Winding order and culling](3d-basics.html#winding-order-and-culling).

**World matrix.** The matrix that places a 3D object in the world, with its position, rotation and scale. See [Three matrices](3d-basics.html#three-matrices).

## X

**XNA.** Microsoft's C# game framework, discontinued in 2013. MonoGame began as an open-source implementation of it, which is why XNA tutorials still mostly apply. See [A short history](introduction.html#a-short-history).

**XNB.** The file format of built content, made by the content pipeline and read by `Content.Load`. See [How it fits together](content-pipeline.html#how-it-fits-together).
