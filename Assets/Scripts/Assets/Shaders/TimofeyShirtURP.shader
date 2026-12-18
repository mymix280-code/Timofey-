Shader "Custom/TimofeyShirtURP"
{
    Properties
    {
        _BaseColor ("Shirt Color", Color) = (0.32, 0.68, 0.96, 1)
        _BaseMap ("Fabric Albedo", 2D) = "white" {}
        _UnderlayMap ("See-Through Mask", 2D) = "black" {}
        _UnderlayTint ("Underlay Tint", Color) = (0.85, 0.55, 0.52, 1)
        _SeeThroughStrength ("See-Through Strength", Range(0, 1)) = 0.25
        _Smoothness ("Smoothness", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS    : TEXCOORD0;
                float2 uv          : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_UnderlayMap);
            SAMPLER(sampler_UnderlayMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _UnderlayMap_ST;
                float4 _UnderlayTint;
                float _SeeThroughStrength;
                float _Smoothness;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 fabric = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                float2 maskUV = TRANSFORM_TEX(IN.uv, _UnderlayMap);
                half mask = SAMPLE_TEXTURE2D(_UnderlayMap, sampler_UnderlayMap, maskUV).r;

                Light mainLight = GetMainLight();
                half ndotl = saturate(dot(normalize(IN.normalWS), normalize(mainLight.direction))) * 0.65 + 0.35;

                half blend = saturate(mask * _SeeThroughStrength);
                half3 color = lerp(fabric.rgb, _UnderlayTint.rgb, blend) * ndotl * mainLight.color;
                half alpha = lerp(fabric.a, saturate(fabric.a * 0.82), blend);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
