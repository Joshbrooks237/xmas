Shader "SnowGlobe/Glass"
{
    Properties
    {
        _Tint ("Glass Tint", Color) = (0.70, 0.84, 0.93, 1)
        _FresnelPower ("Fresnel Power", Range(0.4, 10)) = 5.2
        _FresnelIntensity ("Fresnel Intensity", Range(0, 4)) = 2.15
        _ReflectionStrength ("Reflection Strength", Range(0, 3)) = 1.85
        _Smoothness ("Smoothness", Range(0.5, 1)) = 0.985
        _BaseAlpha ("Base Alpha", Range(0, 0.5)) = 0.028
        _RimAlpha ("Rim Alpha", Range(0, 1)) = 0.86
        _SpecularIntensity ("Specular Intensity", Range(0, 6)) = 2.8
        _Thickness ("Thickness Darkening", Range(0, 1)) = 0.18
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "GlassForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull [_Cull]
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _FresnelPower;
                half _FresnelIntensity;
                half _ReflectionStrength;
                half _Smoothness;
                half _BaseAlpha;
                half _RimAlpha;
                half _SpecularIntensity;
                half _Thickness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float fogFactor : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs nrm = GetVertexNormalInputs(input.normalOS);
                output.positionCS = pos.positionCS;
                output.positionWS = pos.positionWS;
                output.normalWS = nrm.normalWS;
                output.fogFactor = ComputeFogFactor(pos.positionCS.z);
                return output;
            }

            half3 SpecularLobe(Light light, half3 normalWS, half3 viewDirWS, half smoothness)
            {
                half3 halfDir = SafeNormalize(light.direction + viewDirWS);
                half NdotH = saturate(dot(normalWS, halfDir));
                half specPower = exp2(10.0h * smoothness + 1.0h);
                half spec = pow(NdotH, specPower) * light.distanceAttenuation * light.shadowAttenuation;
                return light.color * spec;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half NdotV = saturate(dot(normalWS, viewDirWS));
                half fresnel = pow(1.0h - NdotV, _FresnelPower) * _FresnelIntensity;

                half perceptualRoughness = 1.0h - _Smoothness;
                half3 reflectVec = reflect(-viewDirWS, normalWS);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = normalWS;
                inputData.viewDirectionWS = viewDirWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowCoord = float4(0, 0, 0, 0);
                inputData.fogCoord = input.fogFactor;

                half3 env = GlossyEnvironmentReflection(reflectVec, input.positionWS, perceptualRoughness, 1.0h, inputData.normalizedScreenSpaceUV);

                Light mainLight = GetMainLight();
                half3 specular = SpecularLobe(mainLight, normalWS, viewDirWS, _Smoothness) * _SpecularIntensity;

                #if defined(_ADDITIONAL_LIGHTS)
                uint lightsCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightsCount)
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    specular += SpecularLobe(light, normalWS, viewDirWS, _Smoothness) * (_SpecularIntensity * 0.65h);
                LIGHT_LOOP_END
                #endif

                half3 color = _Tint.rgb * (0.035h + _Thickness * 0.10h * (1.0h - NdotV));
                color += env * (_ReflectionStrength * (0.18h + fresnel * 0.95h));
                color += specular;
                color += fresnel * half3(0.88h, 0.95h, 1.0h);

                half alpha = saturate(_BaseAlpha + fresnel * _RimAlpha + length(specular) * 0.10h);
                color = MixFog(color, input.fogFactor);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
