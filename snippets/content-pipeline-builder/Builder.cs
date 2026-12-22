// Content Builder code for the content pipeline chapter.
// It compiles as its own console program, exactly like Content/Content.csproj.
// [snippet:Full]
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new Builder();

if (args.Length > 0)
    builder.Run(args);   // normal case: arguments come from BuildContent.targets
else
    // prints help
    builder.Run(new ContentBuilderParams { Mode = ContentBuilderMode.None });

return builder.FailedToBuild > 0 ? -1 : 0;

public class Builder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:Rules]
        // 1. Build every file in Assets with the default importer and processor.
        content.Include<WildcardRule>("*");

        // 2. Pixel art: no colour key, and no blurring from mipmaps.
        content.Include<WildcardRule>("Sprites/*.png", new TextureImporter(),
            new TextureProcessor
            {
                ColorKeyEnabled = false,
                GenerateMipmaps = false,
            });

        // 3. Data files are copied as they are and read at runtime.
        content.IncludeCopy<WildcardRule>("Data/*.json");

        // 4. Font files are used by .spritefont files, not built on their own.
        content.Exclude<WildcardRule>("Fonts/*.ttf");
        content.Exclude("readme.txt");
        // [/snippet:Rules]

        return content;
    }
}
// [/snippet:Full]

public static class MoreRules
{
    public static void Examples(ContentCollection content)
    {
        // [snippet:Single]
        content.Include("Sprites/player.png");                             // one file, defaults
        // ...with a different output name
        content.Include("Sprites/player.png", "Characters/Player");
        // copy one file (keep the extension)
        content.IncludeCopy("Data/credits.txt", "Data/credits.txt");
        content.Exclude("Sprites/work-in-progress.png");                   // leave one file out
        // [/snippet:Single]

        // [snippet:Regex]
        // Only .png and .wav files inside the Sprites or Sounds folders.
        content.Include<RegexRule>(@"^(Sprites|Sounds)/.*\.(png|wav)$");
        // [/snippet:Regex]

        // [snippet:Rename]
        // Flatten every sound into Audio/, whatever subfolder it came from.
        // The function receives the path without its extension, e.g. "Sounds/UI/click".
        content.Include<WildcardRule>("Sounds/*.wav", outputPath: path =>
            $"Audio/{Path.GetFileName(path)}");
        // [/snippet:Rename]

        // [snippet:Music]
        // Long .wav files as streamed music (Song) instead of sound effects.
        content.Include<WildcardRule>("Music/*.wav", new WavImporter(), new SongProcessor());
        // [/snippet:Music]

        // [snippet:EffectDefines]
        content.Include("Effects/Bloom.fx", new EffectImporter(), new EffectProcessor
        {
            Defines = "QUALITY=2",
        });
        // [/snippet:EffectDefines]
    }
}
