// A Content Builder rule from the tilemaps chapter.
using Microsoft.Xna.Framework.Content.Pipeline;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new TileMapBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class TileMapBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:CopyRule]
        content.IncludeCopy<WildcardRule>("Levels/*.txt");
        // [/snippet:CopyRule]

        return content;
    }
}
