// StylizedFPSUI - gamma-like alpha blending for UI in a Linear color space project.
//
// In Linear color space the GPU blends translucent pixels in linear space, so dark translucent panels
// over a light background (and soft edges) look lighter and hazier than in image editors, which blend
// in gamma space. StylizedFPSUI_GammaBlendAlpha keeps the color and returns an alpha that gives the
// gamma-space result over a backdrop that contrasts with the pixel's brightness (the average of its
// gamma-space channels): a dark pixel over a light backdrop, a light pixel over a dark one.
// Over other backdrops the result is close, not exact.
//
// Materials expose it as _GammaBlend (0 = plain linear blending, 1 = gamma-like). Shaders call it only
// outside UNITY_COLORSPACE_GAMMA, so a Gamma color space project renders exactly as before.

#ifndef STYLIZEDFPSUI_UI_GAMMA_BLEND_INCLUDED
#define STYLIZEDFPSUI_UI_GAMMA_BLEND_INCLUDED

// rgbLinear: the pixel color in linear space (not premultiplied). alpha: its opacity. amount: _GammaBlend.
// darkest: 0 = the pixel's brightness is the average of its channels (default), 1 = its darkest channel. Use 1 for
// saturated colors drawn over light backgrounds (the kit's gradient overlays): there the dark channel decides how
// vivid the result looks, and the average would make it paler.
inline half StylizedFPSUI_GammaBlendAlphaKey(half3 rgbLinear, half alpha, half amount, half darkest)
{
    half3 g = half3(LinearToGammaSpaceExact(rgbLinear.r), LinearToGammaSpaceExact(rgbLinear.g),
                    LinearToGammaSpaceExact(rgbLinear.b));
    half gc = lerp((g.r + g.g + g.b) / 3.0, min(g.r, min(g.g, g.b)), darkest);   // brightness of the pixel (gamma)
    half lc = GammaToLinearSpaceExact(gc);
    half gd = 1.0 - gc;                                         // assumed backdrop, contrasting with the pixel
    half gt = lerp(gd, gc, alpha);                              // gamma-space blend result
    half ld = GammaToLinearSpaceExact(gd);
    half lt = GammaToLinearSpaceExact(gt);
    half den = ld - lc;
    half fixedAlpha = abs(den) > 0.002 ? saturate((ld - lt) / den) : alpha;
    return lerp(alpha, fixedAlpha, amount);
}

inline half StylizedFPSUI_GammaBlendAlpha(half3 rgbLinear, half alpha, half amount)
{
    return StylizedFPSUI_GammaBlendAlphaKey(rgbLinear, alpha, amount, 0.0);
}

// Exact gamma-space blending over a known solid backdrop (e.g. a page's opaque background color), for
// "Blend SrcAlpha OneMinusSrcAlpha". rgbLinear / alpha: the pixel (linear, not premultiplied); backdropLinear: the
// color under it. Returns the color and alpha whose linear blend over that backdrop equals the gamma-space blend.
// The alpha is raised only where the color alone cannot reach the result. Over other backdrops: close to normal blending.
inline float4 StylizedFPSUI_GammaBlendOverBackdrop(float3 rgbLinear, float alpha, float3 backdropLinear)
{
    if (alpha <= 0.0001) return float4(rgbLinear, alpha);
    float3 bg = float3(LinearToGammaSpaceExact(backdropLinear.r), LinearToGammaSpaceExact(backdropLinear.g),
                       LinearToGammaSpaceExact(backdropLinear.b));
    float3 cg = float3(LinearToGammaSpaceExact(rgbLinear.r), LinearToGammaSpaceExact(rgbLinear.g),
                       LinearToGammaSpaceExact(rgbLinear.b));
    float3 tg = lerp(bg, cg, alpha);
    float3 target = float3(GammaToLinearSpaceExact(tg.r), GammaToLinearSpaceExact(tg.g), GammaToLinearSpaceExact(tg.b));
    // color = (target - backdrop * (1 - a)) / a must stay in 0..1
    float3 needDark = backdropLinear > target ? 1.0 - target / max(backdropLinear, 1e-5) : 0.0;
    float3 needLight = target > backdropLinear ? (target - backdropLinear) / max(1.0 - backdropLinear, 1e-5) : 0.0;
    float a = saturate(max(alpha, max(max(max(needDark.r, needDark.g), needDark.b), max(max(needLight.r, needLight.g), needLight.b))));
    float3 rgb = saturate((target - backdropLinear * (1.0 - a)) / max(a, 1e-5));
    return float4(rgb, a);
}

#endif
