// Content Builder code for the content extensions chapter.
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
        // LevelImporter's attribute claims the .level extension, so the "*" rule
        // above already builds levels with it. To change a setting, give the
        // importer and processor yourself:
        content.Include<WildcardRule>("Levels/*.level", new LevelImporter(),
            new LevelProcessor { MaxColumns = 400 });
        // [/snippet:Rules]
        return content;
    }
}
