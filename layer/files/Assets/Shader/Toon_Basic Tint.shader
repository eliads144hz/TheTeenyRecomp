Shader "Toon/Basic Tint" {
	Properties {
		_Color ("Main Color", Color) = (0.5,0.5,0.5,1)
		_TintColor ("Tint Color", Color) = (1,1,1,0)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_ToonShade ("ToonShader Cubemap(RGB)", CUBE) = "" {}
	}
	SubShader {
		Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
		Pass {
			Cull Back Lighting Off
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
samplerCUBE _ToonShade;
fixed3 toon(v2f i) { return texCUBE(_ToonShade, normalize(i.n)).rgb; }

fixed4 frag(v2f i) : SV_Target { fixed4 c = _Color * tex2D(_MainTex, i.uv); return fixed4(2.0 * toon(i) * c.rgb + _TintColor.rgb * _TintColor.a, c.a); } // K3 k15: original GLES program / render state (additive tint)
ENDCG
		}
	}
	Fallback Off
}
