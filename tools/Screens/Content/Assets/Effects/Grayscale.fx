// [snippet:Header]
// One file for every platform. The content builder compiles it with a
// different compiler for each, and these lines adapt the code to each one.
#if OPENGL
    #define SV_POSITION POSITION
    #define SV_TARGET COLOR
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#elif SM6
    #define VS_SHADERMODEL vs_6_0
    #define PS_SHADERMODEL ps_6_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// The texture being drawn. Shader Model 6 (DirectX 12 and Vulkan) needs
// separate texture and sampler objects in fixed slots.
#if SM6
    Texture2D SpriteTexture : register(t0);
    SamplerState SpriteTextureSampler : register(s0);
    #define SAMPLE_SPRITE(uv) SpriteTexture.Sample(SpriteTextureSampler, uv)
#else
    Texture2D SpriteTexture;
    sampler2D SpriteTextureSampler = sampler_state { Texture = <SpriteTexture>; };
    #define SAMPLE_SPRITE(uv) tex2D(SpriteTextureSampler, uv)
#endif

// What SpriteBatch's vertex shader hands to the pixel shader.
struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};
// [/snippet:Header]

// [snippet:Grayscale]
float Amount;   // 0 = full colour, 1 = completely grey. Set it from C#.

float4 MainPS(VertexShaderOutput input) : SV_TARGET
{
    float4 color = SAMPLE_SPRITE(input.TextureCoordinates) * input.Color;
    // How bright the colour looks to us: green counts most, blue least.
    float gray = dot(color.rgb, float3(0.299, 0.587, 0.114));
    color.rgb = lerp(color.rgb, gray.xxx, Amount);
    return color;
}

technique SpriteDrawing
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
// [/snippet:Grayscale]
