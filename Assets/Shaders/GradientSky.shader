// A simple sky that blends from one colour at the horizon to another overhead.
// Keep the horizon colour the same as the scene's fog colour, so the sea fades into the sky.
Shader "ShipShip/Gradient Sky"
{
    Properties
    {
        _HorizonColor ("Horizon Color", Color) = (0.85, 0.93, 0.95, 1)
        _TopColor ("Top Color", Color) = (0.30, 0.58, 0.90, 1)
        _BlendHeight ("Blend Height", Range(0.05, 1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _HorizonColor;
                half4 _TopColor;
                half _BlendHeight;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half height = normalize(input.direction).y;
                return lerp(_HorizonColor, _TopColor, smoothstep(0, _BlendHeight, height));
            }
            ENDHLSL
        }
    }
}
