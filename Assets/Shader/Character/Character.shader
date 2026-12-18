Shader "Character/ModelCharacter_PBL"
{
    Properties
    {
        _Color("Color", Color) = (0.85, 0.85, 0.85, 1)
        _Diffuse("Diffuse（颜色贴图）", 2D) = "white" {}
        _Normal("Normal（法线贴图）", 2D) = "bump" {}
        _MaskRGlossGAOBMetalATransmission("Mask(R=Gloss 光泽度/G=AO/B=Metal 金属度/A=Transmission 透光度)", 2D) = "white" {}
        _MetalReflection_map("MetalReflection_map（金属反射贴图）", Cube) = "_Skybox" {}
        _Metallic("Metallic（金属度）", Range(0, 1)) = 0
        _Gloss("Gloss（光泽度）", Range(0, 1)) = 0
        _NormalPower("Normal Power（法线强度）", Range(0, 5)) = 1
        _AmbientOcclusionAO("AmbientOcclusion（AO强度）", Range(0, 5)) = 1
        _LightWrapColor("LightWrap Color（环境光颜色）", Color) = (0.8, 0.86, 0.88, 1)
        _TransmissionColor("Transmission Color（透光颜色）", Color) = (1, 0, 0, 1)
        _RimLight_power("RimLight_power（边缘光强度）", Float) = 0
        _RimLight_color("RimLight_color（边缘光颜色）", Color) = (0, 0, 0, 0)
        [HideInInspector] _Cutoff("Alpha cutoff", Range(0, 1)) = 0.5
        [HideInInspector][Enum(No, 0, Yes, 1)] _Mode("Mode", Float) = 0
        _ColorMask("ColorMask（颜色遮罩图）", 2D) = "white" {}
        _Hue("Hue", Range(0, 359)) = 0
        _Saturation("Saturation", Range(0, 3.0)) = 0
        _Value("Value", Range(0, 3.0)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "TransparentCutout"
            "Queue" = "Transparent"
            "UniversalMaterialType" = "Lit"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha, Zero OneMinusSrcAlpha
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex CharacterVertex
            #pragma fragment CharacterFragment

            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _ CHANGE_COLOR

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Diffuse);
            SAMPLER(sampler_Diffuse);
            TEXTURE2D(_Normal);
            SAMPLER(sampler_Normal);
            TEXTURE2D(_MaskRGlossGAOBMetalATransmission);
            SAMPLER(sampler_MaskRGlossGAOBMetalATransmission);
            TEXTURECUBE(_MetalReflection_map);
            SAMPLER(sampler_MetalReflection_map);
            TEXTURE2D(_ColorMask);
            SAMPLER(sampler_ColorMask);

            CBUFFER_START(UnityPerMaterial)
                float4 _Diffuse_ST;
                float4 _Normal_ST;
                float4 _MaskRGlossGAOBMetalATransmission_ST;
                float4 _ColorMask_ST;
                half4 _Color;
                half _Gloss;
                half _Metallic;
                half _NormalPower;
                half _AmbientOcclusionAO;
                half4 _LightWrapColor;
                half4 _TransmissionColor;
                half _RimLight_power;
                half4 _RimLight_color;
                half _Cutoff;
                half _Hue;
                half _Saturation;
                half _Value;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float3 tangentWS : TEXCOORD3;
                float3 bitangentWS : TEXCOORD4;
                float4 shadowCoord : TEXCOORD5;
                half fogFactor : TEXCOORD6;
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            half3 RGBToHSV(half3 rgb)
            {
                half maxChannel = max(rgb.r, max(rgb.g, rgb.b));
                half minChannel = min(rgb.r, min(rgb.g, rgb.b));
                half delta = maxChannel - minChannel;

                half hue = 0.0h;
                if (abs(delta) > 1e-5h)
                {
                    if (abs(maxChannel - rgb.r) < 1e-5h)
                        hue = (rgb.g - rgb.b) / delta + (rgb.g < rgb.b ? 6.0h : 0.0h);
                    else if (abs(maxChannel - rgb.g) < 1e-5h)
                        hue = (rgb.b - rgb.r) / delta + 2.0h;
                    else
                        hue = (rgb.r - rgb.g) / delta + 4.0h;
                    hue *= 60.0h;
                }

                half saturation = maxChannel > 1e-5h ? delta / maxChannel : 0.0h;
                return half3(hue, saturation, maxChannel);
            }

            half3 HSVConvertToRGB(half3 hsv)
            {
                hsv.z = saturate(hsv.z + 0.03h);

                if (abs(hsv.y) < 1e-5h)
                    return half3(hsv.z, hsv.z, hsv.z);

                half hue = hsv.x / 60.0h;
                int sector = (int)floor(hue);
                half fraction = hue - sector;
                half value = hsv.z;
                half saturation = hsv.y;

                half p = value * (1.0h - saturation);
                half q = value * (1.0h - saturation * fraction);
                half t = value * (1.0h - saturation * (1.0h - fraction));

                half3 rgb = value.xxx;
                if (sector == 0) rgb = half3(value, t, p);
                else if (sector == 1) rgb = half3(q, value, p);
                else if (sector == 2) rgb = half3(p, value, t);
                else if (sector == 3) rgb = half3(p, q, value);
                else if (sector == 4) rgb = half3(t, p, value);
                else rgb = half3(value, p, q);
                return rgb;
            }

            half3 TranfColorHSV(half3 color, half mask)
            {
                half3 hsv = RGBToHSV(color);
                hsv.x = hsv.x + _Hue;
                hsv.y = saturate(hsv.y + _Saturation * mask);
                hsv.z = saturate(hsv.z + _Value * mask);
                half3 changed = HSVConvertToRGB(hsv);
                return lerp(color, changed, saturate(mask));
            }

            Varyings CharacterVertex(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.uv = TRANSFORM_TEX(input.uv, _Diffuse);

                VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normals = GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionWS = positions.positionWS;
                output.positionCS = positions.positionCS;
                output.normalWS = normals.normalWS;
                output.tangentWS = normals.tangentWS;
                output.bitangentWS = normals.bitangentWS;
                output.shadowCoord = TransformWorldToShadowCoord(output.positionWS);
                output.fogFactor = ComputeFogFactor(positions.positionCS.z);

                return output;
            }

            half4 CharacterFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_Normal, sampler_Normal, input.uv), _NormalPower).xyz;
                normalTS = lerp(half3(0.0h, 0.0h, 1.0h), normalTS, saturate(_NormalPower));

                float3x3 tangentToWorld = float3x3(
                    input.tangentWS,
                    input.bitangentWS,
                    input.normalWS);
                float3 normalWS = normalize(TransformTangentToWorld(normalTS, tangentToWorld));
                float3 viewDirection = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 viewReflectDirection = reflect(-viewDirection, normalWS);

                half4 albedo = SAMPLE_TEXTURE2D(_Diffuse, sampler_Diffuse, input.uv) * _Color;
                clip(albedo.a - _Cutoff);

                half4 mask = SAMPLE_TEXTURE2D(_MaskRGlossGAOBMetalATransmission,
                    sampler_MaskRGlossGAOBMetalATransmission, input.uv);

                half gloss = saturate(mask.r * _Gloss);
                half roughness = saturate(1.0h - mask.r * _Gloss);
                roughness = max(roughness * roughness, 0.002h);
                half metalMask = saturate(mask.b * _Metallic);

                half3 cubeReflection = SAMPLE_TEXTURECUBE(
                    _MetalReflection_map,
                    sampler_MetalReflection_map,
                    viewReflectDirection).rgb;
                half3 specularColor = saturate(_Metallic * mask.b *
                    lerp(1.0h.xxx - cubeReflection, mask.rrr, input.normalWS));

                Light mainLight = GetMainLight(input.shadowCoord);
                float3 lightDirection = normalize(mainLight.direction);
                half3 lightColor = mainLight.color * mainLight.distanceAttenuation * mainLight.shadowAttenuation;

                float3 halfDirection = normalize(viewDirection + lightDirection);
                float ndotl = saturate(dot(normalWS, lightDirection));
                float ldotH = saturate(dot(lightDirection, halfDirection));
                float ndotV = saturate(abs(dot(normalWS, viewDirection)));

                // Simplified GGX specular matching the original character shader.
                half alphaRoughness = max(roughness, 0.002h);
                half alphaRoughness2 = alphaRoughness * alphaRoughness;
                half denominator = ndotl * (ndotV * alphaRoughness2 - ndotV + 1.0h) *
                    ndotV * (ndotl * alphaRoughness2 - ndotl + 1.0h) + 1e-7h;
                half dTerm = alphaRoughness2 / (3.14159265h * denominator);
                half fresnel = specularColor + (1.0h.xxx - specularColor) * pow(1.0h - ldotH, 5.0h);
                half3 directSpecular = lightColor * dTerm * fresnel * ndotl;

                half3 indirectSpecular = cubeReflection * fresnel *
                    lerp(1.0h.xxx, specularColor + (1.0h.xxx - specularColor), sqrt(ndotV));

                // Wrapping diffuse + transmission, matching the original mask.A effect.
                half3 transmission = mask.a * _TransmissionColor.rgb * 0.5h;
                half3 wrappedNdotL = ndotl * (1.0h.xxx - transmission);
                half3 wrappedLight = max(0.0h.xxx, wrappedNdotL + transmission);

                half ndotl01 = saturate(dot(normalWS, lightDirection));
                float wrapDotH = saturate(dot(lightDirection, halfDirection));
                float wrapNdL = saturate(dot(normalWS, wrappedNdotL));
                float wrapNv = saturate(dot(normalWS, viewDirection));
                float wrapFd90 = 0.5h + 2.0h * wrapDotH * wrapDotH * (1.0h - gloss);
                half3 wrapLight = (wrappedLight + ((wrapFd90 + 1.0h) * pow(wrapNdL, 4.0h) *
                    (wrapNv * 4.0h + (1.0h - wrapFd90)))) * lightColor;

                half3 ambientDiffuse = SampleSH(normalWS) + _LightWrapColor.rgb;
                ambientDiffuse *= pow(saturate(mask.g), _AmbientOcclusionAO);
                half3 shadedDiffuse = (wrapLight + ambientDiffuse) * albedo.rgb;

                half rim = pow(1.0h - saturate(abs(dot(input.normalWS, viewDirection))), _RimLight_power);
                half3 emissive = rim * _RimLight_color.rgb;

                half3 finalColor = shadedDiffuse + directSpecular + indirectSpecular + emissive;
                finalColor = MixFog(finalColor, input.fogFactor);
                return half4(finalColor, albedo.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            Cull Back
            Offset 1, 1

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex CharacterShadowVertex
            #pragma fragment CharacterShadowFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            TEXTURE2D(_Diffuse);
            SAMPLER(sampler_Diffuse);

            CBUFFER_START(UnityPerMaterial)
                float4 _Diffuse_ST;
                float4 _Normal_ST;
                float4 _MaskRGlossGAOBMetalATransmission_ST;
                float4 _ColorMask_ST;
                half4 _Color;
                half _Gloss;
                half _Metallic;
                half _NormalPower;
                half _AmbientOcclusionAO;
                half4 _LightWrapColor;
                half4 _TransmissionColor;
                half _RimLight_power;
                half4 _RimLight_color;
                half _Cutoff;
                half _Hue;
                half _Saturation;
                half _Value;
            CBUFFER_END

            float3 _LightDirection;
            float3 _LightPosition;

            struct ShadowAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct ShadowVaryings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float4 GetCharacterShadowPositionHClip(ShadowAttributes input)
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);

                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif

                float4 positionCS = TransformWorldToHClip(
                    ApplyShadowBias(positionWS, normalWS, lightDirectionWS));

                #if defined(UNITY_REVERSED_Z)
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif

                return positionCS;
            }

            ShadowVaryings CharacterShadowVertex(ShadowAttributes input)
            {
                ShadowVaryings output = (ShadowVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.uv = TRANSFORM_TEX(input.uv, _Diffuse);
                output.positionCS = GetCharacterShadowPositionHClip(input);
                return output;
            }

            half4 CharacterShadowFragment(ShadowVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 albedo = SAMPLE_TEXTURE2D(_Diffuse, sampler_Diffuse, input.uv) * _Color;
                clip(albedo.a - _Cutoff);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex CharacterDepthVertex
            #pragma fragment CharacterDepthFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Diffuse);
            SAMPLER(sampler_Diffuse);

            CBUFFER_START(UnityPerMaterial)
                float4 _Diffuse_ST;
                float4 _Normal_ST;
                float4 _MaskRGlossGAOBMetalATransmission_ST;
                float4 _ColorMask_ST;
                half4 _Color;
                half _Gloss;
                half _Metallic;
                half _NormalPower;
                half _AmbientOcclusionAO;
                half4 _LightWrapColor;
                half4 _TransmissionColor;
                half _RimLight_power;
                half4 _RimLight_color;
                half _Cutoff;
                half _Hue;
                half _Saturation;
                half _Value;
            CBUFFER_END

            struct DepthAttributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct DepthVaryings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            DepthVaryings CharacterDepthVertex(DepthAttributes input)
            {
                DepthVaryings output = (DepthVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.uv = TRANSFORM_TEX(input.uv, _Diffuse);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 CharacterDepthFragment(DepthVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 albedo = SAMPLE_TEXTURE2D(_Diffuse, sampler_Diffuse, input.uv) * _Color;
                clip(albedo.a - _Cutoff);
                return 0;
            }
            ENDHLSL
        }
    }

    CustomEditor "ModelCharacter_PBL_Shader_GUI"
}