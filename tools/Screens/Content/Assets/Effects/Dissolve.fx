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

// [snippet:Dissolve]
float Amount;          // 0 = whole, 1 = completely gone
float2 TextureSize;    // the texture's size in pixels
float4 EdgeColor;      // the colour of the burning edge

// A random number from 0 to 1 for each texture pixel, the same every frame.
float Random(float2 cell)
{
    return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
}

float4 MainPS(VertexShaderOutput input) : SV_TARGET
{
    float4 color = SAMPLE_SPRITE(input.TextureCoordinates) * input.Color;
    float noise = Random(floor(input.TextureCoordinates * TextureSize));
    if (noise < Amount)
        return float4(0, 0, 0, 0);          // dissolved: transparent
    if (noise < Amount + 0.1)
        return EdgeColor * color.a;         // just about to go: the edge
    return color;
}
// [/snippet:Dissolve]

technique SpriteDrawing
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
