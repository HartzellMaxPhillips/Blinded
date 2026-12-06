#ifndef DISC_BLUR_INCLUDED
#define DISC_BLUR_INCLUDED

// Screen sampling + 12-tap Poisson disc blur for URP Fullscreen Shader Graphs.
//
// IMPORTANT: this file declares _BlitTexture itself, so the graph must NOT
// contain a "URP Sample Buffer" node set to Blit Source (that node declares it
// too, which causes a redefinition error). Use SampleScreen below instead.

#ifndef SHADERGRAPH_PREVIEW
    // Camera color, bound by the Full Screen Pass.
    // Use the XR-aware macro when available, plain 2D texture otherwise
    // (identical for non-VR rendering).
    #ifdef TEXTURE2D_X
        TEXTURE2D_X(_BlitTexture);
        #define DISCBLUR_SAMPLE(uv) SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_DiscBlur_linear_clamp, uv)
    #else
        TEXTURE2D(_BlitTexture);
        #define DISCBLUR_SAMPLE(uv) SAMPLE_TEXTURE2D(_BlitTexture, sampler_DiscBlur_linear_clamp, uv)
    #endif
    SAMPLER(sampler_DiscBlur_linear_clamp);  // inline sampler: bilinear, clamped
#endif

static const float2 kDiscBlurTaps[12] =
{
    float2(-0.326, -0.406), float2(-0.840, -0.074), float2(-0.696,  0.457),
    float2(-0.203,  0.621), float2( 0.962, -0.195), float2( 0.473, -0.480),
    float2( 0.519,  0.767), float2( 0.185, -0.893), float2( 0.507,  0.064),
    float2( 0.896,  0.412), float2(-0.322, -0.933), float2(-0.792, -0.598)
};

float3 DiscBlur_Sample(float2 uv)
{
#ifdef SHADERGRAPH_PREVIEW
    return float3(0.5, 0.5, 0.5);
#else
    return DISCBLUR_SAMPLE(uv).rgb;
#endif
}

// Custom Function name: DiscBlur   (Inputs: UV Vector2, Radius Float | Output: Out Vector3)
void DiscBlur_float(float2 UV, float Radius, out float3 Out)
{
#ifdef SHADERGRAPH_PREVIEW
    Out = float3(0.5, 0.5, 0.5);   // no camera image in the node preview
#else
    float2 texel = _ScreenSize.zw * Radius;   // Radius is in pixels
    float3 sum = DiscBlur_Sample(UV);

    [unroll]
    for (int i = 0; i < 12; i++)
        sum += DiscBlur_Sample(UV + kDiscBlurTaps[i] * texel);

    Out = sum / 13.0;
#endif
}

// Custom Function name: SampleScreen   (Inputs: UV Vector2 | Output: Out Vector3)
// Unblurred camera color, replacing the URP Sample Buffer node.
void SampleScreen_float(float2 UV, out float3 Out)
{
#ifdef SHADERGRAPH_PREVIEW
    Out = float3(0.5, 0.5, 0.5);
#else
    Out = DiscBlur_Sample(UV);
#endif
}

#endif // DISC_BLUR_INCLUDED
