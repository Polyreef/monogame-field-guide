// Content Builder code for the 3D models chapter.
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new Builder();
if (args.Length > 0)
    builder.Run(args);
else
    builder.Run(new ContentBuilderParams { Mode = ContentBuilderMode.None });
return builder.FailedToBuild > 0 ? -1 : 0;

public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();
        content.Include<WildcardRule>("*");

        // [snippet:Rules]
        // glTF (.glb and .gltf): choose the FBX importer. In MonoGame 3.8.6 the
        // default importer for these files builds models that fail to load.
        content.Include<WildcardRule>("Models/*.glb", new FbxImporter(), new ModelProcessor());
        content.Include<WildcardRule>("Models/*.gltf", new FbxImporter(), new ModelProcessor());

        // A model reads its own .bin and texture files, so don't also build
        // them on their own.
        content.Exclude<WildcardRule>("Models/*.bin");
        content.Exclude<WildcardRule>("Models/*.png");
        // [/snippet:Rules]

        // [snippet:Settings]
        // A model made in centimetres, in a program where Z points up.
        content.Include("Models/statue.glb", new FbxImporter(),
            new ModelProcessor
            {
                Scale = 0.01f,          // centimetres to metres
                RotationX = -90f,       // degrees: turns +Z into +Y, standing it up
                // Pixel-art textures: no compression, no mipmaps.
                TextureFormat = TextureProcessorOutputFormat.Color,
                GenerateMipmaps = false,
            });
        // [/snippet:Settings]
        return content;
    }
}
