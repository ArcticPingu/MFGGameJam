Shader "Universal Render Pipeline/2D/Sprite-Shiny"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ShineLocation ("Shine Location", Range(0,1)) = 0
        _ShineWidth ("Shine Width", Range(0,1)) = 0
        _ShineStrength ("Shine Strength", Range(0,1)) = 1
        _BlackThreshold ("Black Threshold (no shine below)", Range(0,1)) = 0.1
        [PerRendererData] _SpriteUVRect ("Sprite UV Rect", Vector) = (0,0,1,1)
        [PerRendererData] _SpriteRight ("Sprite Right", Vector) = (1,0,0,0)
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
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                float2 localUV    : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _ShineLocation;
                float _ShineWidth;
                half  _ShineStrength;
                half  _BlackThreshold;
                float4 _SpriteUVRect;
                float4 _SpriteRight;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.localUV = (IN.uv - _SpriteUVRect.xy) / max(_SpriteUVRect.zw, 1e-5);
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);


                float2 p = IN.localUV - 0.5;
                float2 r = _SpriteRight.xy;
                float2 w = p.x * r + p.y * float2(-r.y, r.x);
                float d = (w.x + w.y) * 0.5 + 0.5;
                half brightness = max(color.r, max(color.g, color.b));
                if (abs(d - _ShineLocation) < _ShineWidth && brightness > _BlackThreshold)
                {
                    color.rgb += color.a * _ShineStrength;
                }

                color *= IN.color;

                color.rgb *= color.a;
                return color;
            }
            ENDHLSL
        }
    }
}
