// The Content Builder rule for Ember files, from the particles chapter.
// [snippet:Usings]
using MonoGame.Extended.Content.Pipeline.Particles;
// [/snippet:Usings]
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new ParticleBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class ParticleBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:Rule]
        content.Include<WildcardRule>("Particles/*.ember",
            new ParticleEffectImporter(), new ParticleEffectProcessor());
        content.Include<WildcardRule>("Particles/*.png");
        // [/snippet:Rule]

        return content;
    }
}
