#ifndef TOTAL_BLINDNESS_INCLUDED
#define TOTAL_BLINDNESS_INCLUDED

// Total blindness for a URP Fullscreen Shader Graph.
// Black screen. White outlines on nearby things. Real surfaces in dim grey
// inside a small sphere around the reveal point (the hand).
//
// The Full Screen Pass must ask for Depth and Normal or the outlines have
// nothing to read. BlindnessSwitcher turns those on for this condition.

#include "Assets/Braeden/Shaders/DiscBlur.hlsl"

#ifndef SHADERGRAPH_PREVIEW
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
#endif

// Set every frame by RevealPoint.cs. xyz is the world position, w is the radius.
// A radius of 0 means there is no reveal point.
float4 _BlindRevealPoint;

#ifndef SHADERGRAPH_PREVIEW

float TotalBlindness_EyeDepth(float2 uv)
{
    return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
}

// Roberts cross. Four diagonal samples, compared in two pairs.
float TotalBlindness_Edge(float2 uv, float thickness)
{
    float2 o = _ScreenSize.zw * thickness;
    float2 uv0 = uv + float2(-o.x, -o.y);
    float2 uv1 = uv + float2( o.x,  o.y);
    float2 uv2 = uv + float2(-o.x,  o.y);
    float2 uv3 = uv + float2( o.x, -o.y);

    float d0 = TotalBlindness_EyeDepth(uv0);
    float d1 = TotalBlindness_EyeDepth(uv1);
    float d2 = TotalBlindness_EyeDepth(uv2);
    float d3 = TotalBlindness_EyeDepth(uv3);

    // Divide by the nearest depth so a 5 cm step reads the same at arm's length
    // and across the room. Without it far walls light up and near objects do not.
    float nearest = max(min(min(d0, d1), min(d2, d3)), 0.01);
    float depthDiff = (abs(d1 - d0) + abs(d3 - d2)) / nearest;

    float3 n0 = SampleSceneNormals(uv0);
    float3 n1 = SampleSceneNormals(uv1);
    float3 n2 = SampleSceneNormals(uv2);
    float3 n3 = SampleSceneNormals(uv3);
    float normalDiff = length(n1 - n0) + length(n3 - n2);

    // 0.05 is a depth jump of about 5% of the distance to the surface.
    // Lower catches the floor at shallow angles and draws stripes on it.
    float depthEdge = smoothstep(0.05, 0.10, depthDiff);

    // 0.4 is roughly a 25 degree crease. Lower outlines every rounded surface.
    float normalEdge = smoothstep(0.4, 0.8, normalDiff);

    return saturate(max(depthEdge, normalEdge));
}

#endif

// Custom Function name: TotalBlindness
// Inputs:  UV Vector2, OutlineRange Float, OutlineThickness Float, RevealBrightness Float
// Output:  Out Vector3
void TotalBlindness_float(float2 UV, float OutlineRange, float OutlineThickness,
                          float RevealBrightness, out float3 Out)
{
#ifdef SHADERGRAPH_PREVIEW
    Out = float3(0.0, 0.0, 0.0);
#else
    float rawDepth = SampleSceneDepth(UV);
    #if !UNITY_REVERSED_Z
        // OpenGL stores depth as -1..1 in clip space. Everything else is 0..1.
        rawDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, rawDepth);
    #endif
    float3 worldPos = ComputeWorldSpacePosition(UV, rawDepth, UNITY_MATRIX_I_VP);

    // Outlines fade out over the last 40% of the range so there is no hard ring.
    float fromCamera = distance(worldPos, _WorldSpaceCameraPos);
    float nearby = 1.0 - smoothstep(OutlineRange * 0.6, OutlineRange, fromCamera);

    float radius = _BlindRevealPoint.w;
    float fromHand = distance(worldPos, _BlindRevealPoint.xyz);
    // The step keeps a radius of 0 from revealing the single point at the origin.
    float revealed = (1.0 - smoothstep(radius * 0.6, radius, fromHand)) * step(0.0001, radius);

    float edge = TotalBlindness_Edge(UV, max(OutlineThickness, 0.5));

    // Standard luma weights. Grey so the hand gives shape and text, not colour.
    float grey = dot(DiscBlur_Sample(UV), float3(0.2126, 0.7152, 0.0722));

    float outline = edge * max(nearby, revealed);
    float surface = grey * RevealBrightness * revealed;

    Out = saturate(outline + surface).xxx;
#endif
}

#endif // TOTAL_BLINDNESS_INCLUDED
