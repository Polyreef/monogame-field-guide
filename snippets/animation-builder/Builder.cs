// The Content Builder rule for Aseprite files, from the animation chapter.
// [snippet:Usings]
using MonoGame.Aseprite.Content.Pipeline.Importers;
using MonoGame.Aseprite.Content.Pipeline.Processors;
// [/snippet:Usings]
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new AsepriteBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class AsepriteBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:Rule]
        content.Include<WildcardRule>("Aseprite/*.aseprite",
            new AsepriteFileContentImporter(), new AsepriteFileContentProcessor());
        // [/snippet:Rule]

        return content;
    }
}
