// Content rules for Brick Breaker.
// See https://docs.monogame.net/articles/getting_started/content_pipeline/content_builder_project.html

using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new Builder();

if (args.Length > 0)
    builder.Run(args);
else
    builder.Run(new ContentBuilderParams { Mode = ContentBuilderMode.None });   // prints help

return builder.FailedToBuild > 0 ? -1 : 0;

public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // Pixel art: keep every colour exactly as drawn.
        content.Include<WildcardRule>("Sprites/*.png", new TextureImporter(),
            new TextureProcessor { ColorKeyEnabled = false });

        // Sound effects (.wav) and music (.ogg), with the default importers.
        content.Include<WildcardRule>("Sounds/*.wav");
        content.Include<WildcardRule>("Music/*.ogg");

        // Fonts: the .spritefont files describe them; they find the .ttf next to them.
        content.Include<WildcardRule>("Fonts/*.spritefont");

        return content;
    }
}
