Shader "Photoshop/Overlay" {
	Properties {
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
		_Color ("Main Color", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Pass {
			Cull Off ZWrite Off Lighting Off Fog { Mode Off } Blend DstColor SrcColor // K3 k15: original GLES program / render state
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

fixed4 frag(v2f i) : SV_Target { fixed4 t = tex2D(_MainTex, i.uv); fixed4 f = fixed4(i.color.rgb * t.rgb * 1.5 * _Color.rgb, i.color.a * t.a * _Color.a); return lerp(fixed4(0.5, 0.5, 0.5, 0.5), f, f.a); } // K3 k15: original GLES program / render state (2x overlay)
ENDCG
		}
	}
	Fallback Off
}
