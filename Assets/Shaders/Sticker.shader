// The stickers of the gift box. The front shows the sticker picture, the back is plain white paper,
// so when a sticker bends while you peel it, you see its back. Unlit, like the sprites.
Shader "Peel Party/Sticker"
{
    Properties
    {
        [MainTexture] _MainTex ("Sticker", 2D) = "white" {}
        _BackColor ("Back of the sticker", Color) = (0.96, 0.95, 0.98, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Sticker"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _BackColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 colour = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                if (!IS_FRONT_VFACE(face, true, false))
                {
                    // the back: white paper, only where the sticker itself is (not its soft shadow)
                    colour = half4(_BackColor.rgb, smoothstep(0.35, 0.65, colour.a));
                }
                // the mesh colour darkens the bend a little and flashes red when a sticker rips
                colour *= input.color;
                return colour;
            }
            ENDHLSL
        }
    }
}
