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

// [snippet:Wave]
float Time;            // seconds, increased every frame from C#
float Amplitude;       // how far to shift, as a fraction of the width: 0.03 = 3%
float Frequency;       // how close together the waves are: 6.28 = one wave per height

float4 MainPS(VertexShaderOutput input) : SV_TARGET
{
    float2 uv = input.TextureCoordinates;
    // Each row is shifted sideways by a different amount, moving over time.
    uv.x += sin(uv.y * Frequency + Time * 4.0) * Amplitude;
    return SAMPLE_SPRITE(uv) * input.Color;
}
// [/snippet:Wave]

technique SpriteDrawing
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
