// The 3D chapters: tests of the claims, and the pictures.
using System;
using System.Collections.Generic;
using System.Linq;
using Basics3D;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Screens;

public partial class Game1
{
    private static string Name(object state) => state switch
    {
        DepthStencilState d => d.Name ?? "custom",
        BlendState b => b.Name ?? "custom",
        RasterizerState r => r.Name ?? "custom",
        SamplerState s => s.Name ?? "custom",
        _ => state?.ToString() ?? "null",
    };

    private RenderTarget2D Target(int w, int h, DepthFormat depth) =>
        new RenderTarget2D(GraphicsDevice, w, h, false, SurfaceFormat.Color, depth);

    private void ThreeDTests()
    {
        Console.WriteLine($"Forward {Vector3.Forward}, Backward {Vector3.Backward}, Up {Vector3.Up}, Right {Vector3.Right}");
        Console.WriteLine($"back buffer depth: {GraphicsDevice.PresentationParameters.DepthStencilFormat}; preferred: {_graphics.PreferredDepthStencilFormat}");
        Console.WriteLine($"default states: depth {Name(GraphicsDevice.DepthStencilState)}, blend {Name(GraphicsDevice.BlendState)}, raster {Name(GraphicsDevice.RasterizerState)}, sampler {Name(GraphicsDevice.SamplerStates[0])}");

        // What SpriteBatch leaves behind.
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        GraphicsDevice.BlendState = BlendState.Opaque;
        GraphicsDevice.RasterizerState = RasterizerState.CullNone;
        GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
        _sb.Begin();
        _sb.Draw(_pixel, new Rectangle(0, 0, 1, 1), Color.Transparent);
        _sb.End();
        Console.WriteLine($"after SpriteBatch.Begin()/End(): depth {Name(GraphicsDevice.DepthStencilState)}, blend {Name(GraphicsDevice.BlendState)}, raster {Name(GraphicsDevice.RasterizerState)}, sampler {Name(GraphicsDevice.SamplerStates[0])}");

        var effect = new BasicEffect(GraphicsDevice) { VertexColorEnabled = true };

        // Winding: the left triangle is clockwise on screen, the right one counter-clockwise.
        VertexPositionColor V(float x, float y, Color c) => new(new Vector3(x, y, 0.5f), c);
        var tris = new[]
        {
            V(-0.5f, 0.8f, Color.Red), V(-0.1f, -0.8f, Color.Red), V(-0.9f, -0.8f, Color.Red),
            V(0.5f, 0.8f, Color.Lime), V(0.1f, -0.8f, Color.Lime), V(0.9f, -0.8f, Color.Lime),
        };
        foreach (var raster in new[] { RasterizerState.CullCounterClockwise, RasterizerState.CullClockwise, RasterizerState.CullNone })
        {
            var rt = Target(16, 8, DepthFormat.Depth24);
            GraphicsDevice.SetRenderTarget(rt);
            GraphicsDevice.Clear(Color.Black);
            GraphicsDevice.RasterizerState = raster;
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;
            effect.World = effect.View = effect.Projection = Matrix.Identity;
            effect.CurrentTechnique.Passes[0].Apply();
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, tris, 0, 2);
            GraphicsDevice.SetRenderTarget(null);
            string name = raster.Name;
            _later.Add(() => Console.WriteLine($"winding with {name}: clockwise triangle {(ReadPixel(rt, 4, 5).R > 0 ? "drawn" : "culled")}, counter-clockwise {(ReadPixel(rt, 12, 5).G > 0 ? "drawn" : "culled")}"));
        }

        // Depth: a near red square drawn first, then a far blue one behind it.
        VertexPositionColor[] Square(float z, Color c) => new[]
        {
            new VertexPositionColor(new Vector3(-1, 1, z), c), new VertexPositionColor(new Vector3(1, 1, z), c),
            new VertexPositionColor(new Vector3(1, -1, z), c), new VertexPositionColor(new Vector3(-1, 1, z), c),
            new VertexPositionColor(new Vector3(1, -1, z), c), new VertexPositionColor(new Vector3(-1, -1, z), c),
        };
        var near = Square(1f, Color.Red);
        var far = Square(-1f, Color.Blue);
        foreach (var (label, depthFormat, depthState) in new[]
        {
            ("Depth24 target, DepthStencilState.Default", DepthFormat.Depth24, DepthStencilState.Default),
            ("Depth24 target, DepthStencilState.None", DepthFormat.Depth24, DepthStencilState.None),
            ("target without depth, DepthStencilState.Default", DepthFormat.None, DepthStencilState.Default),
        })
        {
            var rt = Target(8, 8, depthFormat);
            GraphicsDevice.SetRenderTarget(rt);
            GraphicsDevice.Clear(Color.Black);
            GraphicsDevice.DepthStencilState = depthState;
            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            GraphicsDevice.BlendState = BlendState.Opaque;
            effect.World = Matrix.Identity;
            effect.View = Matrix.CreateLookAt(new Vector3(0, 0, 5), Vector3.Zero, Vector3.Up);
            effect.Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4, 1f, 0.1f, 100f);
            effect.CurrentTechnique.Passes[0].Apply();
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, near, 0, 2);
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, far, 0, 2);
            GraphicsDevice.SetRenderTarget(null);
            _later.Add(() => { var c = ReadPixel(rt, 4, 4); Console.WriteLine($"depth, {label}: centre is {(c.R > 0 ? "red (near, correct)" : c.B > 0 ? "blue (far, wrong)" : c.ToString())}"); });
        }

        // Lighting without normals.
        try
        {
            var rt = Target(8, 8, DepthFormat.Depth24);
            GraphicsDevice.SetRenderTarget(rt);
            var lit = new BasicEffect(GraphicsDevice) { VertexColorEnabled = true, LightingEnabled = true };
            lit.CurrentTechnique.Passes[0].Apply();
            GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, tris, 0, 2);
            GraphicsDevice.SetRenderTarget(null);
            Console.WriteLine("lighting with VertexPositionColor: no exception");
        }
        catch (Exception e)
        {
            GraphicsDevice.SetRenderTarget(null);
            Console.WriteLine($"lighting with VertexPositionColor: {e.GetType().Name}: {e.Message}");
        }

        // Picking.
        var viewport = new Viewport(0, 0, 800, 450);
        var cam = new OrbitCamera { Target = new Vector3(0, 0.5f, 0), Yaw = 0f, Pitch = 0.3f, Distance = 10f };
        var proj = cam.GetProjection(viewport);
        var ray = Picking.ScreenRay(new Point(400, 225), viewport, cam.View, proj);
        Console.WriteLine($"camera at {cam.Position}; centre ray starts {ray.Position} dir {ray.Direction}");
        var straight = new Crate { Position = Vector3.Zero };
        var unit = new BoundingBox(new Vector3(-0.5f), new Vector3(0.5f));
        var toLocal = Matrix.Invert(straight.World);
        var local = new Ray(Vector3.Transform(ray.Position, toLocal), Vector3.TransformNormal(ray.Direction, toLocal));
        var worldBox = new BoundingBox(new Vector3(-0.5f, 0, -0.5f), new Vector3(0.5f, 1, 0.5f));
        Console.WriteLine($"picking unturned crate: local-space distance {local.Intersects(unit)}, world box distance {ray.Intersects(worldBox)}");
        var big = new Crate { Position = Vector3.Zero, Size = 2f, Turn = MathHelper.PiOver4 };
        toLocal = Matrix.Invert(big.World);
        local = new Ray(Vector3.Transform(ray.Position, toLocal), Vector3.TransformNormal(ray.Direction, toLocal));
        // The turned crate's front corner points at the camera: at x = 0 the nearest point is the corner, at z = sqrt(2).
        Console.WriteLine($"picking size 2 crate turned 45 degrees: distance {local.Intersects(unit)} (corner at z = {MathF.Sqrt(2):0.###})");
        // Rays that pass beside a turned crate but through the box around it.
        var turned = new Crate { Position = Vector3.Zero, Turn = MathHelper.PiOver4 };
        var turnedLocal = Matrix.Invert(turned.World);
        var aabb = BoundingBox.CreateFromPoints(unit.GetCorners().Select(c => Vector3.Transform(c, turned.World)));
        int wrong = 0, tested = 0;
        for (int x = 300; x <= 500; x++)
            for (int y = 150; y <= 300; y += 5)
            {
                var r = Picking.ScreenRay(new Point(x, y), viewport, cam.View, proj);
                var l = new Ray(Vector3.Transform(r.Position, turnedLocal), Vector3.TransformNormal(r.Direction, turnedLocal));
                bool exact = l.Intersects(unit) != null, box = r.Intersects(aabb) != null;
                if (box) tested++;
                if (box && !exact) wrong++;
            }
        Console.WriteLine($"turned crate: of {tested} sampled rays that hit its axis-aligned box, {wrong} miss the crate itself");
        GraphicsDevice.SetRenderTarget(_rt);
    }

    private void ThreeDTriangle()
    {
        var rt = new RenderTarget2D(GraphicsDevice, 480, 300, false, SurfaceFormat.Color, DepthFormat.Depth24, 4, RenderTargetUsage.DiscardContents);
        GraphicsDevice.SetRenderTarget(rt);
        GraphicsDevice.Clear(Color.CornflowerBlue);
        var effect = new BasicEffect(GraphicsDevice) { VertexColorEnabled = true };
        effect.World = Matrix.Identity;
        effect.View = Matrix.CreateLookAt(new Vector3(0, 0, 5), Vector3.Zero, Vector3.Up);
        effect.Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4, 480f / 300f, 0.1f, 100f);
        GraphicsDevice.RasterizerState = RasterizerState.CullNone;
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        var tri = new[]
        {
            new VertexPositionColor(new Vector3(0, 1, 0), Color.Red),
            new VertexPositionColor(new Vector3(1, -1, 0), Color.Lime),
            new VertexPositionColor(new Vector3(-1, -1, 0), Color.Blue),
        };
        effect.CurrentTechnique.Passes[0].Apply();
        GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, tri, 0, 1);
        GraphicsDevice.SetRenderTarget(_rt);
        _sb.Begin();
        _sb.Draw(rt, Vector2.Zero, Color.White);
        _sb.End();
    }

    private void DrawCrateScene(RenderTarget2D target, Matrix view, Matrix projection, Crate hovered, List<Crate> crates, BasicEffect effect, VertexBuffer vb, IndexBuffer ib, Texture2D crateTex, Texture2D groundTex, Color sky)
    {
        GraphicsDevice.SetRenderTarget(target);
        GraphicsDevice.Clear(sky);
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        GraphicsDevice.BlendState = BlendState.Opaque;
        GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
        GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
        effect.View = view;
        effect.Projection = projection;
        effect.World = Matrix.Identity;
        effect.Texture = groundTex;
        effect.EmissiveColor = Vector3.Zero;
        effect.CurrentTechnique.Passes[0].Apply();
        GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, Shapes.Ground(40), 0, 2);
        GraphicsDevice.SetVertexBuffer(vb);
        GraphicsDevice.Indices = ib;
        effect.Texture = crateTex;
        foreach (var crate in crates)
        {
            effect.World = crate.World;
            effect.EmissiveColor = crate == hovered ? new Vector3(0.25f, 0.2f, 0f) : Vector3.Zero;
            effect.CurrentTechnique.Passes[0].Apply();
            GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, 12);
        }
    }

    private (BasicEffect, VertexBuffer, IndexBuffer, Texture2D, Texture2D, Color) CrateKit()
    {
        var crateTex = Content.Load<Texture2D>("Textures/crate");
        var groundTex = new Texture2D(GraphicsDevice, 2, 2);
        groundTex.SetData(new[] { new Color(120, 170, 90), new Color(100, 150, 75), new Color(100, 150, 75), new Color(120, 170, 90) });
        var (v, i) = Shapes.Cube();
        var vb = new VertexBuffer(GraphicsDevice, typeof(VertexPositionNormalTexture), v.Length, BufferUsage.WriteOnly);
        vb.SetData(v);
        var ib = new IndexBuffer(GraphicsDevice, IndexElementSize.SixteenBits, i.Length, BufferUsage.WriteOnly);
        ib.SetData(i);
        var sky = new Color(150, 190, 230);
        var effect = new BasicEffect(GraphicsDevice) { TextureEnabled = true, LightingEnabled = true };
        effect.AmbientLightColor = new Vector3(0.45f, 0.45f, 0.5f);
        effect.DirectionalLight0.Enabled = true;
        effect.DirectionalLight0.Direction = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.3f));
        effect.DirectionalLight0.DiffuseColor = new Vector3(0.65f, 0.6f, 0.5f);
        effect.DirectionalLight0.SpecularColor = Vector3.Zero;
        effect.PreferPerPixelLighting = true;
        effect.FogEnabled = true;
        effect.FogColor = sky.ToVector3();
        effect.FogStart = 20f;
        effect.FogEnd = 45f;
        return (effect, vb, ib, crateTex, groundTex, sky);
    }

    private void ThreeDCrates()
    {
        ThreeDTests();
        const int W = 900, H = 460;
        var (effect, vb, ib, crateTex, groundTex, sky) = CrateKit();
        var crates = new List<Crate>
        {
            new() { Position = new Vector3(0, 0, 0) },
            new() { Position = new Vector3(1.1f, 0, 0.2f), Turn = 0.3f },
            new() { Position = new Vector3(0.5f, 1, 0.1f), Turn = -0.2f },
            new() { Position = new Vector3(-3, 0, 2), Size = 1.6f, Turn = 0.8f },
        };
        var cam = new OrbitCamera { Target = new Vector3(-0.5f, 0.8f, 0.5f), Yaw = 0.55f, Pitch = 0.38f, Distance = 8.5f };
        var viewport = new Viewport(0, 0, W, H);
        var proj = cam.GetProjection(viewport);
        // "Hover" the crate under this point, found with the chapter's picking code.
        var mouse = new Point(560, 170);
        var ray = Picking.ScreenRay(mouse, viewport, cam.View, proj);
        Crate hovered = null; float best = float.MaxValue;
        var unit = new BoundingBox(new Vector3(-0.5f), new Vector3(0.5f));
        foreach (var c in crates)
        {
            var m = Matrix.Invert(c.World);
            float? d = new Ray(Vector3.Transform(ray.Position, m), Vector3.TransformNormal(ray.Direction, m)).Intersects(unit);
            if (d < best) { best = d.Value; hovered = c; }
        }
        Console.WriteLine($"figure: mouse {mouse} hovers crate {crates.IndexOf(hovered)} at distance {best:0.00}");
        var rt = new RenderTarget2D(GraphicsDevice, W, H, false, SurfaceFormat.Color, DepthFormat.Depth24, 4, RenderTargetUsage.DiscardContents);
        DrawCrateScene(rt, cam.View, proj, hovered, crates, effect, vb, ib, crateTex, groundTex, sky);
        GraphicsDevice.SetRenderTarget(_rt);
        _sb.Begin();
        _sb.Draw(rt, Vector2.Zero, Color.White);
        Label("Right-drag to turn, wheel to zoom", new Vector2(12, 10), Color.White);
        _sb.End();
        // The mouse pointer.
        _sb.Begin(samplerState: SamplerState.PointClamp);
        var arrow = new[] { "X.........", "XX........", "XWX.......", "XWWX......", "XWWWX.....", "XWWWWX....", "XWWWWWX...", "XWWWWWWX..", "XWWWWXXXX.", "XWXWWX....", "XX.XWWX...", "X...XWX...", ".....XX..." };
        for (int y = 0; y < arrow.Length; y++)
            for (int x = 0; x < arrow[y].Length; x++)
                if (arrow[y][x] != '.')
                    _sb.Draw(_pixel, new Rectangle(mouse.X + x * 2, mouse.Y + y * 2, 2, 2), arrow[y][x] == 'X' ? Color.Black : Color.White);
        _sb.End();
    }

    private void ModelTests(Model windmill, Model crate)
    {
        foreach (var (name, model) in new[] { ("windmill", windmill), ("crate", crate) })
        {
            Console.WriteLine($"{name}: {model.Bones.Count} bones: " + string.Join(", ", model.Bones.Select(b => $"{b.Index} {b.Name} (parent {b.Parent?.Name ?? "none"}, translation {b.Transform.Translation})")));
            foreach (var mesh in model.Meshes)
            {
                Console.WriteLine($"  mesh {mesh.Name}: bone {mesh.ParentBone.Name}, {mesh.MeshParts.Count} parts, sphere {mesh.BoundingSphere.Center} r {mesh.BoundingSphere.Radius:0.00}");
                foreach (var part in mesh.MeshParts)
                {
                    var e = part.Effect;
                    if (e is BasicEffect b)
                        Console.WriteLine($"    part: {part.PrimitiveCount} triangles, BasicEffect diffuse {b.DiffuseColor}, texture {(b.TextureEnabled ? $"{b.Texture?.Width}x{b.Texture?.Height}" : "none")}, lighting {b.LightingEnabled}, vertex colours {b.VertexColorEnabled}, specular {b.SpecularColor} power {b.SpecularPower}");
                    else
                        Console.WriteLine($"    part: {part.PrimitiveCount} triangles, {e?.GetType().Name}");
                }
            }
        }
        var view = Matrix.CreateLookAt(new Vector3(0, 3, 12), new Vector3(0, 2, 0), Vector3.Up);
        var proj = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4, 16f / 9f, 0.1f, 200f);
        var frustum = new BoundingFrustum(view * proj);
        var bones = new Matrix[windmill.Bones.Count];
        windmill.CopyAbsoluteBoneTransformsTo(bones);
        foreach (var (label, world) in new[] { ("in front of the camera", Matrix.Identity), ("behind the camera", Matrix.CreateTranslation(0, 0, 30)), ("far to the side", Matrix.CreateTranslation(40, 0, 0)), ("just off the right edge", Matrix.CreateTranslation(10.5f, 0, 0)) })
        {
            var visible = windmill.Meshes.Where(m => frustum.Intersects(m.BoundingSphere.Transform(bones[m.ParentBone.Index] * world))).Select(m => m.Name);
            Console.WriteLine($"culling, windmill {label}: drawn meshes = [{string.Join(", ", visible)}]");
        }
        var vp = new Viewport(0, 0, 800, 450);
        var cam = new OrbitCamera { Target = new Vector3(0, 0.5f, 0), Pitch = 0.3f, Distance = 10f };
        foreach (var pt in new[] { new Point(400, 225), new Point(400, 0), new Point(700, 400) })
        {
            var r = Picking.ScreenRay(pt, vp, cam.View, cam.GetProjection(vp));
            Console.WriteLine($"ground point under {pt}: {Picking.GroundPoint(r)?.ToString() ?? "null"}");
        }
        try { var _ = windmill.Bones["Nope"]; }
        catch (Exception e) { Console.WriteLine($"Bones[\"Nope\"]: {e.GetType().Name}: {e.Message}"); }
    }

    private void DrawModelParts(Model model, Matrix world, Matrix view, Matrix projection, Vector3 fog, bool fogOn)
    {
        var bones = new Matrix[model.Bones.Count];
        model.CopyAbsoluteBoneTransformsTo(bones);
        foreach (var mesh in model.Meshes)
        {
            foreach (BasicEffect e in mesh.Effects)
            {
                e.World = bones[mesh.ParentBone.Index] * world;
                e.View = view;
                e.Projection = projection;
                e.FogEnabled = fogOn;
                e.FogColor = fog;
                e.FogStart = 20f;
                e.FogEnd = 45f;
            }
            mesh.Draw();
        }
    }

    private void ThreeDModels()
    {
        const int W = 900, H = 460;
        var windmill = Content.Load<Model>("Models/windmill");
        var crate = Content.Load<Model>("Models/crate");
        ModelTests(windmill, crate);
        foreach (var m in new[] { windmill, crate })
            foreach (var mesh in m.Meshes)
                foreach (BasicEffect e in mesh.Effects)
                {
                    e.EnableDefaultLighting();
                    e.PreferPerPixelLighting = true;
                }
        var blades = windmill.Bones["Blades"];
        blades.Transform = Matrix.CreateRotationZ(0.35f) * blades.Transform;

        var (effect, vb, ib, crateTex, groundTex, sky) = CrateKit();
        var cam = new OrbitCamera { Target = new Vector3(0, 2.4f, 0), Yaw = 0.5f, Pitch = 0.22f, Distance = 11f };
        var viewport = new Viewport(0, 0, W, H);
        var proj = cam.GetProjection(viewport);
        var rt = new RenderTarget2D(GraphicsDevice, W, H, false, SurfaceFormat.Color, DepthFormat.Depth24, 4, RenderTargetUsage.DiscardContents);
        DrawCrateScene(rt, cam.View, proj, null, new List<Crate>(), effect, vb, ib, crateTex, groundTex, sky);
        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
        DrawModelParts(windmill, Matrix.Identity, cam.View, proj, sky.ToVector3(), true);
        DrawModelParts(crate, Matrix.CreateRotationY(0.4f) * Matrix.CreateTranslation(2.2f, 0, 1.6f), cam.View, proj, sky.ToVector3(), true);
        DrawModelParts(crate, Matrix.CreateRotationY(0.25f) * Matrix.CreateTranslation(2.25f, 1f, 1.55f), cam.View, proj, sky.ToVector3(), true);
        DrawModelParts(crate, Matrix.CreateRotationY(1.1f) * Matrix.CreateTranslation(-2.4f, 0, 1.2f), cam.View, proj, sky.ToVector3(), true);
        GraphicsDevice.SetRenderTarget(_rt);
        _sb.Begin();
        _sb.Draw(rt, Vector2.Zero, Color.White);
        _sb.End();
    }
}
