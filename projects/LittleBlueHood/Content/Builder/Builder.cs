/// <summary>
/// Entry point for your Content Builder project.
/// When run it builds your content according to the content collection.
/// </summary>
/// <remarks>
/// For more details regarding the Content Builder, see the MonoGame documentation:
///
///    https://docs.monogame.net/articles/getting_started/content_pipeline/content_builder_project.html
///
/// </remarks>

using Microsoft.Xna.Framework.Content.Pipeline;
using MonoGame.Aseprite.Content.Pipeline.Importers;
using MonoGame.Aseprite.Content.Pipeline.Processors;
using MonoGame.Extended.Content.Pipeline.Tilemaps;
using MonoGame.Extended.Content.Pipeline.Tilemaps.Tiled;
using MonoGame.Framework.Content.Pipeline.Builder;


// If you need to debug the content build process you can enable
// this, build your game, then attach the debugger when prompted.
//System.Diagnostics.Debugger.Launch();


var builder = new Builder();

// We depend on the build arguments from the command line which
// are typically passed from your game project build commands.
if (args.Length > 0)
    builder.Run(args);

else
{
    // NOTE: You could create your own ContentBuilderParams
    // and configure it and pass it to Run if you don't want
    // to depend on the caller passing the right arguments.

    // Calling this will just return the help message.
    builder.Run(new ContentBuilderParams { Mode = ContentBuilderMode.None });
}

return builder.FailedToBuild > 0 ? -1 : 0;


public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // The levels. The tileset and its picture are built together with them.
        content.Include<WildcardRule>("Hood/Maps/*.tmx",
            new TiledTilemapImporter(), new TilemapProcessor());

        // Characters and things from Aseprite, and the other pictures.
        content.Include<WildcardRule>("Hood/*.aseprite",
            new AsepriteFileContentImporter(), new AsepriteFileContentProcessor());
        content.Include<WildcardRule>("Hood/*.png");

        // Sound effects (.wav) and music (.ogg), with the default importers.
        content.Include<WildcardRule>("Sounds/*.wav");
        content.Include<WildcardRule>("Music/*.ogg");

        // Fonts are copied as they are: the libraries read them while the game runs.
        content.IncludeCopy<WildcardRule>("Fonts/*.ttf");

        return content;
    }
}
