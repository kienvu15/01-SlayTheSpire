
Shader "UI/CardGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        _GlowColor ("Glow Color (HDR)", Color) = (2.2, 0.5, 1.4, 1)
        _GlowRange ("Glow Range (px)", Range(1, 80)) = 24
        _GlowSharpness ("Glow Sharpness", Range(0.02, 1)) = 0.18
        _InnerMargin ("Inner Margin (px)", Range(0, 60)) = 20
        _CornerRadius ("Corner Radius (px)", Range(0, 60)) = 8

        _PulseSpeed ("Pulse Speed", Range(0, 5)) = 1.5
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.2

        // UI Mask Stencil
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15

        // RectMask2D
        [HideInInspector] _ClipRect ("Clip Rect", Vector) = (-32767, -32767, 32767, 32767)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        // Stencil support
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

        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float4 worldPosition : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _MainTex_TexelSize;

            float4 _GlowColor;

            float _GlowRange;
            float _GlowSharpness;
            float _InnerMargin;
            float _CornerRadius;

            float _PulseSpeed;
            float _PulseAmount;

            float4 _ClipRect;

            // =========================
            // VERTEX
            // =========================

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.worldPosition = mul(
                    unity_ObjectToWorld,
                    IN.positionOS
                );

                OUT.positionHCS = TransformObjectToHClip(
                    IN.positionOS.xyz
                );

                OUT.uv = IN.uv;
                OUT.color = IN.color;

                return OUT;
            }

            // =========================
            // FRAGMENT
            // =========================

            half4 frag(Varyings IN) : SV_Target
            {
                // Pixel space
                float2 px = IN.uv * _MainTex_TexelSize.zw;

                float2 center = _MainTex_TexelSize.zw * 0.5;

                float2 halfSize = center - _InnerMargin;

                // Rounded rectangle SDF
                float2 d = abs(px - center) - halfSize + _CornerRadius;

                float dist =
                    length(max(d, 0.0)) +
                    min(max(d.x, d.y), 0.0) -
                    _CornerRadius;

                // Pulse animation
                float pulse =
                    1.0 +
                    sin(_Time.y * _PulseSpeed * 6.2831) *
                    _PulseAmount;

                // Glow calculation
                float glow = exp(
                    -max(dist, 0.0) * _GlowSharpness
                );

                // Inner glow
                glow +=
                    0.25 *
                    exp(dist * 0.15) *
                    (dist < 0.0);

                glow *= _GlowColor.a * pulse;

                glow = saturate(glow);

                // Final color
                half4 finalColor = half4(
                    _GlowColor.rgb * glow * IN.color.rgb,
                    glow * IN.color.a
                );

                // =========================
                // RectMask2D CLIPPING
                // =========================

                #ifdef UNITY_UI_CLIP_RECT

                    float2 inside =
                        step(_ClipRect.xy, IN.worldPosition.xy) *
                        step(IN.worldPosition.xy, _ClipRect.zw);

                    finalColor.a *= inside.x * inside.y;

                #endif

                // =========================
                // ALPHA CLIP
                // =========================

                #ifdef UNITY_UI_ALPHACLIP

                    clip(finalColor.a - 0.001);

                #endif

                return finalColor;
            }

            ENDHLSL
        }
    }
}
