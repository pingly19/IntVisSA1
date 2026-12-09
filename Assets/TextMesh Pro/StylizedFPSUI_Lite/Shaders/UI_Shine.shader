// StylizedFPSUI - UI shader of the Shine material (additive).
// A tilted light band sweeping left -> right as Progress goes 0 -> 1.
// band     = saturate(1 - |(U + V * Tilt) - lerp(-0.5, Tilt + 1.5, Progress)| / Width)   (UV origin top-left)
// k        = band * band * Mask.a * Intensity
// Emissive = Color.rgb * k,  Opacity = k
// Additive blending adds Emissive * Opacity to the destination and leaves destination alpha untouched,
// done here with "Blend SrcAlpha One, Zero One" (so the visible contribution is Color * k * k).
// _Color is the effect color (not a UI tint).
// Vertex color: alpha only (scales the additive contribution); its RGB is ignored.
Shader "StylizedFPSUI Lite/UI/Shine"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)

        [NoScaleOffset] _Mask ("Mask (A)", 2D) = "white" {}
        _Progress ("Progress", Range(0, 1)) = 0
        _Intensity ("Intensity", Float) = 0.85
        _Tilt ("Tilt", Float) = 0.35
        _Width ("Width", Float) = 0.16

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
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
        Blend SrcAlpha One, Zero One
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
            float _UIMaskSoftnessX;
            float _UIMaskSoftnessY;

            sampler2D _Mask;
            float _Progress;
            float _Intensity;
            float _Tilt;
            float _Width;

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
                float2 uv = IN.texcoord;
                // Flip V so the math below uses a top-left origin (uGUI uv0 starts at the bottom-left).
                float2 uvTopDown = float2(uv.x, 1.0 - uv.y);

                float diagonal = uvTopDown.x + uvTopDown.y * _Tilt;
                float center = lerp(-0.5, _Tilt + 1.5, _Progress);
                float band = saturate(1.0 - abs(diagonal - center) / _Width);

                // Sample "Mask" with the uGUI uv (same image orientation)
                float maskA = tex2D(_Mask, uv).a;
                float k = band * band * maskA * _Intensity;

                float3 emissive = _Color.rgb * k;
                float4 color = float4(emissive, saturate(k));

                // Vertex alpha (Image.color.a, CanvasGroup.alpha), rounded like UI/Default
                color.a *= round(IN.color.a * 255.0) / 255.0;

                #ifdef UNITY_UI_CLIP_RECT
                float2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(IN.mask.xy)) * IN.mask.zw);
                color.a *= m.x * m.y;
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
