Shader "UI/URP/Blur Background"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture (mask/shape)", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BlurRadius ("Blur Radius", Range(0, 12)) = 4
        _TintStrength ("Tint Strength", Range(0, 1)) = 0.25

        // UI stencil / masking support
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
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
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
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "UIBlur"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);            SAMPLER(sampler_MainTex);
            TEXTURE2D(_CameraOpaqueTexture); SAMPLER(sampler_CameraOpaqueTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4  _Color;
                half   _BlurRadius;
                half   _TintStrength;
            CBUFFER_END

            float4 _ClipRect;       // set by UI Mask / RectMask2D
            half4  _TextureSampleAdd;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                float4 screenPos  : TEXCOORD1;
                float4 worldPos   : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs v = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = v.positionCS;
                OUT.screenPos  = v.positionNDC;       // xy / w = screen UV
                OUT.worldPos   = IN.positionOS;
                OUT.uv         = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color      = IN.color * _Color;
                return OUT;
            }

            // 12-tap Vogel disc blur: cheap and smooth enough for mobile GPUs
            half3 BlurScene(float2 uv, float radius)
            {
                const int SAMPLES = 12;
                const float GOLDEN_ANGLE = 2.39996323;

                // Aspect-correct so the blur is circular, not stretched
                float2 texel = float2(_ScreenParams.w - 1.0, _ScreenParams.z - 1.0); // (1/w, 1/h)
                float2 scale = texel * radius;

                half3 sum = SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, uv).rgb;
                float weightSum = 1.0;

                UNITY_UNROLL
                for (int i = 0; i < SAMPLES; i++)
                {
                    float r = sqrt((i + 0.5) / SAMPLES);
                    float a = i * GOLDEN_ANGLE;
                    float2 offset = float2(cos(a), sin(a)) * r * scale * 3.0;
                    float w = 1.0 - r * 0.5;   // soft falloff toward edge
                    sum += SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, uv + offset).rgb * w;
                    weightSum += w;
                }
                return sum / weightSum;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;

                half3 blurred = BlurScene(screenUV, _BlurRadius);

                // Sprite alpha acts as the shape mask (rounded corners etc.)
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) + _TextureSampleAdd;

                half3 rgb = lerp(blurred, IN.color.rgb, _TintStrength);
                half4 col = half4(rgb, sprite.a * IN.color.a);

                #ifdef UNITY_UI_CLIP_RECT
                    float2 inside = step(_ClipRect.xy, IN.worldPos.xy) * step(IN.worldPos.xy, _ClipRect.zw);
                    col.a *= inside.x * inside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                    clip(col.a - 0.001);
                #endif

                return col;
            }
            ENDHLSL
        }
    }
    Fallback "UI/Default"
}