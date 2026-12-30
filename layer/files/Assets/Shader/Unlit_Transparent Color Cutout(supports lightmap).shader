Shader "Unlit/Transparent Color Cutout(supports lightmap)" {
	Properties {
		_Color ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="TransparentCutout" }
		Pass {
			Cull Back Lighting Off // K3 k15: original GLES program / render state
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_ST;
fixed4 _Color; fixed4 _TintColor; fixed _Cutoff;
struct a2v { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; float3 normal : NORMAL; };
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; float3 n : TEXCOORD1; };
v2f vert(a2v v) {
	v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex);
	o.color = v.color; o.n = mul((float3x3)UNITY_MATRIX_MV, v.normal); return o;
}
fixed3 tint(fixed3 c) { return lerp(c, _TintColor.rgb, _TintColor.a); }

fixed4 frag(v2f i) : SV_Target { fixed4 c = tex2D(_MainTex, i.uv) * _Color; if (c.a <= _Cutoff) discard; return c; } // K3 k15: original GLES program / render state (no-lightmap variant) // GF-TODO: the VertexLMRGBM lightmap variant is not reproduced
ENDCG
		}
	}
	Fallback Off
}
