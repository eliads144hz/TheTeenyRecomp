Shader "tk2d/Blend2TexVertexColor" {
	Properties {
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_GradientTex ("Gradient (RGBA)", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Cull Off ZWrite Off Lighting Off Fog { Mode Off } Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_ST; sampler2D _GradientTex;
fixed4 _Color; fixed4 _TintColor; fixed _Cutoff;
struct a2v { float4 vertex : POSITION; float2 uv : TEXCOORD0; float2 uv2 : TEXCOORD1; fixed4 color : COLOR; float3 normal : NORMAL; };
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; float3 n : TEXCOORD1; float2 uv2 : TEXCOORD2; };
v2f vert(a2v v) {
	v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex);
	o.color = v.color; o.uv2 = v.uv2; o.n = mul((float3x3)UNITY_MATRIX_MV, v.normal); return o;
}
fixed3 tint(fixed3 c) { return lerp(c, _TintColor.rgb, _TintColor.a); }

fixed4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) * tex2D(_GradientTex, i.uv2) * i.color; } // K3 k15: original GLES program / render state
ENDCG
		}
	}
	Fallback Off
}
