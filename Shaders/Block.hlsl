Texture2D textureBlock : register(t0);
SamplerState samp : register(s0);

cbuffer ConstantBuffer : register(b0)
{
    row_major float4x4 worldMatrix;
    row_major float4x4 viewMatrix;
    row_major float4x4 projectionMatrix;
}

struct VSInput
{
    float2 uv : TEXCOORD;
    float3 position : POSITION;
    float4 color : COLOR;
};

struct PSInput
{
    float2 uv : TEXCOORD;
    float4 position : SV_POSITION;
    float4 color : COLOR;
};

PSInput VSMain(VSInput input)
{
    PSInput output;
    
    float4 outputPosition = float4(input.position, 1.0);
    outputPosition = mul(outputPosition, worldMatrix);
    outputPosition = mul(outputPosition, viewMatrix);
    outputPosition = mul(outputPosition, projectionMatrix);
    
    output.uv = input.uv;
    output.position = outputPosition;
    output.color = input.color;
    
    return output;
}

float4 PSMain(PSInput input) : SV_TARGET
{
    return textureBlock.Sample(samp, input.uv);
}