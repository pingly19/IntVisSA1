// StylizedFPSUI - UI shader of the Gradient_Teal, Gradient_Horizontal and Gradient_Vertical materials (alpha blended).
// In a Linear project the alpha is adjusted for gamma-like blending (UIGammaBlend.cginc, _GammaBlend); a gradient
// drawn over a light background sets _GammaBlendDarkest = 1 (its darkest channel decides).
// Over a known solid background color, _BackdropExact + _Backdrop give the exact gamma-space result
// (Gradient_Vertical_OnTeal / _OnGray).
// GradientAxis 0 = left->right (Gradient_Horizontal), GradientAxis 1 = top->bottom (Gradient_Vertical).
// value    = lerp(lerp(U, V, GradientAxis), 1 - lerp(U, V, GradientAxis), GradientReverse)   (UV origin top-left)
// s        = smoothstep(gradientStart, gradientEnd, value)
// Emissive = lerp(ColorA.rgb, ColorB.rgb, s)
// Opacity  = lerp(ColorA.a,   ColorB.a,   s)
// Vertex color: alpha only (Image.color.a / CanvasGroup); its RGB is ignored.
Shader "StylizedFPSUI Lite/UI/Gradient"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _ColorA ("ColorA", Color) = (0.1686, 1, 0.8157, 1)
        _ColorB ("ColorB", Color) = (0, 0, 0, 0)
        _GradientAxis ("GradientAxis (0 = U / left-right, 1 = V / top-down)", Range(0, 1)) = 0
        _GradientReverse ("GradientReverse", Range(0, 1)) = 0
        _gradientStart ("gradientStart", Float) = 0.15
        _gradientEnd ("gradientEnd", Float) = 0.75

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0

        _GammaBlend ("Gamma Blend (0 = linear, 1 = gamma-like)", Range(0, 1)) = 1
        _GammaBlendDarkest ("Gamma Blend: darkest channel decides (1 over light backgrounds)", Range(0, 1)) = 0
        [ToggleUI] _BackdropExact ("Linear: Exact Over Backdrop", Float) = 0
        _Backdrop ("Linear: Backdrop Color", Color) = (0.5, 0.5, 0.5, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #include "UIGammaBlend.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                float4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float4 mask          : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex; // uGUI compatibility only, not sampled (the shader has no sprite input)
            float4 _Color;
            float4 _ClipRect;
            float _GammaBlend;
            float _GammaBlendDarkest;
            float _BackdropExact;
            float4 _Backdrop;
            float _UIMaskSoftnessX;
            float _UIMaskSoftnessY;

            float4 _ColorA;
            float4 _ColorB;
            float _GradientAxis;
            float _GradientReverse;
            float _gradientStart;
            float _gradientEnd;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                float4 vPosition = UnityObjectToClipPos(v.vertex);
                OUT.worldPosition = v.vertex;
                OUT.vertex = vPosition;

                float2 pixelSize = vPosition.w;
                pixelSize /= float2(1, 1) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));

                float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
                OUT.mask = float4(v.vertex.xy * 2 - clampedRect.xy - clampedRect.zw, 0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize.xy)));

                OUT.texcoord = v.texcoord;
                OUT.color = v.color;
                return OUT;
            }

            float4 frag(v2f IN) : SV_Target
            {
                // Flip V so the math below uses a top-left origin (uGUI uv0 starts at the bottom-left).
                float2 uvTopDown = float2(IN.texcoord.x, 1.0 - IN.texcoord.y);

                float axisValue = lerp(uvTopDown.x, uvTopDown.y, _GradientAxis);
                float value = lerp(axisValue, 1.0 - axisValue, _GradientReverse);
                float s = smoothstep(_gradientStart, _gradientEnd, value);

                float3 emissive = lerp(_ColorA.rgb, _ColorB.rgb, s);
                float opacity = lerp(_ColorA.a, _ColorB.a, s);

                float4 color = float4(emissive, saturate(opacity)) * _Color;

                // Vertex alpha (Image.color.a, CanvasGroup.alpha), rounded like UI/Default
                color.a *= round(IN.color.a * 255.0) / 255.0;

                #ifdef UNITY_UI_CLIP_RECT
                float2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(IN.mask.xy)) * IN.mask.zw);
                color.a *= m.x * m.y;
                #endif

                #ifndef UNITY_COLORSPACE_GAMMA
                // Over a known solid background (_BackdropExact): the exact gamma-space result; otherwise gamma-like alpha.
                if (_BackdropExact > 0.5) color = StylizedFPSUI_GammaBlendOverBackdrop(color.rgb, color.a, _Backdrop.rgb);
                else color.a = StylizedFPSUI_GammaBlendAlphaKey(color.rgb, color.a, _GammaBlend, _GammaBlendDarkest);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
        ENDCG
        }
    }
}
