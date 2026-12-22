// A Content Builder rule from the audio chapter.
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Audio;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new AudioBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class AudioBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:QualityRule]
        // ConversionQuality needs: using Microsoft.Xna.Framework.Content.Pipeline.Audio;
        content.Include<WildcardRule>("Sounds/Ambient/*.wav", new WavImporter(),
            new SoundEffectProcessor { Quality = ConversionQuality.Medium });
        // [/snippet:QualityRule]

        return content;
    }
}
