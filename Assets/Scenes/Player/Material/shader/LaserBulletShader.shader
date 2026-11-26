
Shader "Custom/LaserBulletShader"
{
    Properties
    {
        _Intensity ("Emission Intensity", Float) = 3
        _CoreWidth ("Core Width", Range(0.01, 0.5)) = 0.12
        _GlowWidth ("Glow Width", Range(0.05, 1)) = 0.65
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Intensity;
                float _CoreWidth;
                float _GlowWidth;
            CBUFFER_END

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
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;

                // 横方向の中心からの距離
                float x = abs(uv.x - 0.5) * 2.0;

                // 縦方向の長さ
                float y = uv.y;

                // 尾と先端を細くする
                float tail = smoothstep(0.0, 0.12, y);
                float tip = 1.0 - smoothstep(0.78, 1.0, y);

                float shape = min(tail, tip);

                // 外側の青い発光
                float glow =
                    1.0 - smoothstep(
                        shape * _GlowWidth,
                        shape * _GlowWidth + 0.08,
                        x
                    );

                // 中心の白い光
                float core =
                    1.0 - smoothstep(
                        _CoreWidth,
                        _CoreWidth + 0.08,
                        x / max(shape, 0.001)
                    );

                // 青から水色へ
                float3 blue = float3(0.0, 0.15, 1.0);
                float3 cyan = float3(0.0, 0.85, 1.0);
                float3 white = float3(1.0, 1.0, 1.0);

                float3 color = lerp(blue, cyan, glow);
                color = lerp(color, white, core);

                // 発光強度
                float intensity = glow * shape;

                color *= intensity * _Intensity;

                // Particle Systemの色を反映
                color *= input.color.rgb;

                return half4(color, glow * shape * input.color.a);
            }

            ENDHLSL
        }
    }
}
