// A Content Builder rule from the shaders chapter.
using Microsoft.Xna.Framework.Content.Pipeline;
using MonoGame.Framework.Content.Pipeline.Builder;

var builder = new ShaderBuilder();
builder.Run(args);
return builder.FailedToBuild > 0 ? -1 : 0;

public class ShaderBuilder : ContentBuilder
{
    public override IContentCollection GetContentCollection()
    {
        var content = new ContentCollection();

        // [snippet:EffectRule]
        content.Include<WildcardRule>("Effects/*.fx");
        // [/snippet:EffectRule]

        return content;
    }
}
