Shader "SJLW/Effect/Simple_New"
{
	Properties
	{
		_TintColor ("Color", Color) = (0.5,0.5,0.5,1)
        _MainTex ("MainTex", 2D) = "white" {}
        _InvFade ("Soft Particles Factor", Range(0.01,5.0)) = 1.0

		[HideInInspector][Enum(Normal,0, Add,1, Add Smooth, 2)] _Mode("Mode", Float) = 0
		[HideInInspector] _SrcBlend("__src", Float) = 1.0
		[HideInInspector] _DstBlend("__dst", Float) = 0.0
		[HideInInspector][Enum(Off, 0, On, 1)]_zwritee ("ZWrite", Float) = 0.0
		[HideInInspector][Enum(Off, 0, On, 1)]_culll ("Cull", Float) = 0.0
	}
	SubShader
	{
		Tags { "IgnoreProjector" = "True" "Queue" = "Transparent" "RenderType" = "Transparent" }
		Pass {
			Blend [_SrcBlend] [_DstBlend],Zero OneMinusSrcAlpha
			ColorMask RGB
			Cull Off Lighting Off ZWrite[_ZWrite]

			CGPROGRAM
			#pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_particles
            #pragma multi_compile_fog
			#pragma shader_feature _ _AFT_EFFECT_SIMPLE_NORMAL _AFT_EFFECT_SIMPLE_ADD _AFT_EFFECT_SIMPLE_ADD_SMOOTH
			#pragma only_renderers d3d9 d3d11 glcore gles gles3 metal d3d11_9x 

            #include "UnityCG.cginc"

            uniform sampler2D _MainTex;
			uniform fixed4 _MainTex_ST;
            uniform fixed4 _TintColor;
			UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
			uniform fixed _InvFade;

			struct appdata_t {
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				fixed2 texcoord : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				fixed2 texcoord : TEXCOORD0;
				UNITY_FOG_COORDS(1)
#ifdef SOFTPARTICLES_ON
				float4 projPos : TEXCOORD2;
#endif
				UNITY_VERTEX_OUTPUT_STEREO
			};

			v2f vert(appdata_t v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.vertex = UnityObjectToClipPos(v.vertex);
#ifdef SOFTPARTICLES_ON
				o.projPos = ComputeScreenPos(o.vertex);
				COMPUTE_EYEDEPTH(o.projPos.z);
#endif
				o.color = v.color;
#ifdef _AFT_EFFECT_SIMPLE_NORMAL
				o.color *= _TintColor;
#endif
				o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				UNITY_TRANSFER_FOG(o, o.vertex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
#ifdef SOFTPARTICLES_ON
				fixed sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
				fixed partZ = i.projPos.z;
				fixed fade = saturate(_InvFade * (sceneZ - partZ));
				i.color.a *= fade;
#endif
				fixed4 col = fixed4(0, 0, 0, 0);
#ifdef _AFT_EFFECT_SIMPLE_ADD
				//col = _InvFade * _InvFade * 2.0f * i.color * _TintColor * tex2D(_MainTex, i.texcoord);
				col = i.color * _TintColor * tex2D(_MainTex, i.texcoord); col.rgb = col.rgb * _InvFade * _InvFade * 5;
				UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0, 0, 0, 0));
#endif
#ifdef _AFT_EFFECT_SIMPLE_ADD_SMOOTH
				col = _InvFade * _InvFade * i.color * tex2D(_MainTex, i.texcoord);
				col.rgb *= col.a;
				col.rgb = saturate(col.rgb);
				//col.rgb = clamp(col.rgb, 0, 1);
				UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0, 0, 0, 0));
#endif
#ifdef _AFT_EFFECT_SIMPLE_NORMAL
				//col = _InvFade * _InvFade * 2.0f * i.color * tex2D(_MainTex, i.texcoord);
				col = i.color * _TintColor * tex2D(_MainTex, i.texcoord); col.rgb = col.rgb * _InvFade * _InvFade * 5;
				UNITY_APPLY_FOG(i.fogCoord, col);
#endif
				return col;
			}
            ENDCG
        }
    }
	CustomEditor "Effect_Simple_Shader_GUI"
}