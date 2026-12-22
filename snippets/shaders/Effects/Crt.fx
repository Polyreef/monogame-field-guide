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

// [snippet:Crt]
float2 GameSize;       // the size of the game's image in pixels, such as 320 x 180
float Scanlines;       // 0 = none, 1 = strong
float Vignette;        // how much darker the corners get

float4 MainPS(VertexShaderOutput input) : SV_TARGET
{
    float2 uv = input.TextureCoordinates;
    float4 color = SAMPLE_SPRITE(uv) * input.Color;

    // Where we are inside the current row of game pixels: 0 at its top, 1 at
    // its bottom. Darkening the bottom part of each row draws dark lines.
    float row = frac(uv.y * GameSize.y);
    color.rgb *= 1.0 - Scanlines * 0.5 * smoothstep(0.4, 1.0, row);

    // Darker towards the corners, like an old tube.
    float2 fromCenter = uv - 0.5;
    color.rgb *= 1.0 - dot(fromCenter, fromCenter) * Vignette;
    return color;
}
// [/snippet:Crt]

technique SpriteDrawing
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
