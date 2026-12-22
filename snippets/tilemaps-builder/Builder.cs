// The Content Builder rules from the tilemaps chapter.
// [snippet:Usings]
using MonoGame.Extended.Content.Pipeline.Tilemaps;
using MonoGame.Extended.Content.Pipeline.Tilemaps.Tiled;
// [/snippet:Usings]
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new TileMapBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class TileMapBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:TiledRule]
        content.Include<WildcardRule>("Maps/*.tmx",
            new TiledTilemapImporter(), new TilemapProcessor());
        // [/snippet:TiledRule]

        // [snippet:LDtkRule]
        content.Include<WildcardRule>("Maps/*.ldtk",
            new TilemapWorldImporter(), new TilemapWorldProcessor());
        // [/snippet:LDtkRule]

        // [snippet:CopyRule]
        content.IncludeCopy<WildcardRule>("Levels/*.txt");
        // [/snippet:CopyRule]

        return content;
    }
}
