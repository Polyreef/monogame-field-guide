// Font rules for the Content Builder (text chapter).
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new FontBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class FontBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:SpriteFontRules]
        // .spritefont descriptions are built by default...
        content.Include<WildcardRule>("Fonts/*.spritefont");
        // ...but a .ttf would ALSO be built, as a 12 pt ASCII-only font.
        // The .spritefont files find the .ttf on their own, so skip it:
        content.Exclude<WildcardRule>("Fonts/*.ttf");
        // [/snippet:SpriteFontRules]

        // [snippet:TtfRule]
        // Build a font straight from a .ttf, with settings in code:
        content.Include("Fonts/SpaceGrotesk-Medium.ttf", "Fonts/Dialog",
            new FontImporter
            {
                Size = 24,
                UseKerning = true,
                DefaultCharacter = '?',
                // Basic Latin (32-126) is included by default; add accented letters:
                CharacterRegions = { new CharacterRegion('\u00A0', '\u017F') },
            },
            new FontDescriptionProcessor
            {
                TextureFormat = TextureProcessorOutputFormat.Color,   // uncompressed glyphs
            });
        // [/snippet:TtfRule]

        // [snippet:CopyRule]
        // Copy the font files as they are, for FontStashSharp and Gum.
        content.IncludeCopy<WildcardRule>("Fonts/*.ttf");
        // [/snippet:CopyRule]

        return content;
    }
}
