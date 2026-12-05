Shader "TextMeshPro/Distance Field" {
	Properties {
		_FaceTex ("Face Texture", 2D) = "white" {}
		_FaceUVSpeedX ("Face UV Speed X", Range(-5, 5)) = 0
		_FaceUVSpeedY ("Face UV Speed Y", Range(-5, 5)) = 0
		_FaceColor ("Face Color", Vector) = (1,1,1,1)
		_FaceDilate ("Face Dilate", Range(-1, 1)) = 0
		_OutlineColor ("Outline Color", Vector) = (0,0,0,1)
		_OutlineTex ("Outline Texture", 2D) = "white" {}
		_OutlineUVSpeedX ("Outline UV Speed X", Range(-5, 5)) = 0
		_OutlineUVSpeedY ("Outline UV Speed Y", Range(-5, 5)) = 0
		_OutlineWidth ("Outline Thickness", Range(0, 1)) = 0
		_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0
		_Bevel ("Bevel", Range(0, 1)) = 0.5
		_BevelOffset ("Bevel Offset", Range(-0.5, 0.5)) = 0
		_BevelWidth ("Bevel Width", Range(-0.5, 0.5)) = 0
		_BevelClamp ("Bevel Clamp", Range(0, 1)) = 0
		_BevelRoundness ("Bevel Roundness", Range(0, 1)) = 0
		_LightAngle ("Light Angle", Range(0, 6.2831855)) = 3.1416
		_SpecularColor ("Specular", Vector) = (1,1,1,1)
		_SpecularPower ("Specular", Range(0, 4)) = 2
		_Reflectivity ("Reflectivity", Range(5, 15)) = 10
		_Diffuse ("Diffuse", Range(0, 1)) = 0.5
		_Ambient ("Ambient", Range(1, 0)) = 0.5
		_BumpMap ("Normal map", 2D) = "bump" {}
		_BumpOutline ("Bump Outline", Range(0, 1)) = 0
		_BumpFace ("Bump Face", Range(0, 1)) = 0
		_ReflectFaceColor ("Reflection Color", Vector) = (0,0,0,1)
		_ReflectOutlineColor ("Reflection Color", Vector) = (0,0,0,1)
		_Cube ("Reflection Cubemap", Cube) = "black" {}
		_EnvMatrixRotation ("Texture Rotation", Vector) = (0,0,0,0)
		_UnderlayColor ("Border Color", Vector) = (0,0,0,0.5)
		_UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0
		_UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0
		_UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0
		_UnderlaySoftness ("Border Softness", Range(0, 1)) = 0
		_GlowColor ("Color", Vector) = (0,1,0,0.5)
		_GlowOffset ("Offset", Range(-1, 1)) = 0
		_GlowInner ("Inner", Range(0, 1)) = 0.05
		_GlowOuter ("Outer", Range(0, 1)) = 0.05
		_GlowPower ("Falloff", Range(1, 0)) = 0.75
		_WeightNormal ("Weight Normal", Float) = 0
		_WeightBold ("Weight Bold", Float) = 0.5
		_ShaderFlags ("Flags", Float) = 0
		_ScaleRatioA ("Scale RatioA", Float) = 1
		_ScaleRatioB ("Scale RatioB", Float) = 1
		_ScaleRatioC ("Scale RatioC", Float) = 1
		_MainTex ("Font Atlas", 2D) = "white" {}
		_TextureWidth ("Texture Width", Float) = 512
		_TextureHeight ("Texture Height", Float) = 512
		_GradientScale ("Gradient Scale", Float) = 5
		_ScaleX ("Scale X", Float) = 1
		_ScaleY ("Scale Y", Float) = 1
		_PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875
		_VertexOffsetX ("Vertex OffsetX", Float) = 0
		_VertexOffsetY ("Vertex OffsetY", Float) = 0
		_MaskCoord ("Mask Coordinates", Vector) = (0,0,32767,32767)
		_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
		_MaskSoftnessX ("Mask SoftnessX", Float) = 0
		_MaskSoftnessY ("Mask SoftnessY", Float) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
		ColorMask [_ColorMask]
		Cull Off ZWrite Off Lighting Off Fog { Mode Off } ZTest [unity_GUIZTestMode] Blend One OneMinusSrcAlpha
		Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile __ UNDERLAY_ON UNDERLAY_INNER
#include "UnityCG.cginc"
sampler2D _MainTex;
fixed4 _FaceColor, _OutlineColor, _UnderlayColor;
float _FaceDilate, _OutlineWidth, _OutlineSoftness;
float _UnderlayOffsetX, _UnderlayOffsetY, _UnderlayDilate, _UnderlaySoftness;
float _WeightNormal, _WeightBold, _ScaleRatioA, _ScaleRatioC;
float _TextureWidth, _TextureHeight, _GradientScale, _ScaleX, _ScaleY, _PerspectiveFilter;
float _VertexOffsetX, _VertexOffsetY;
struct a2v { float4 vertex : POSITION; float3 normal : NORMAL; fixed4 color : COLOR; float2 uv0 : TEXCOORD0; float2 uv1 : TEXCOORD1; };
struct v2f { float4 pos : SV_POSITION; fixed4 face : COLOR; fixed4 outline : COLOR1; float4 uv : TEXCOORD0; half4 param : TEXCOORD1; half2 under : TEXCOORD2; };
v2f vert(a2v v) {
	v2f o;
	float bold = step(v.uv1.y, 0);
	float4 vert = v.vertex; vert.x += _VertexOffsetX; vert.y += _VertexOffsetY;
	o.pos = UnityObjectToClipPos(vert);
	float2 pixelSize = o.pos.w;
	pixelSize /= float2(_ScaleX, _ScaleY) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
	float scale = rsqrt(dot(pixelSize, pixelSize)) * abs(v.uv1.y) * _GradientScale * 1.5;
	if (UNITY_MATRIX_P[3][3] == 0)
		scale = lerp(abs(scale) * (1 - _PerspectiveFilter), scale, abs(dot(UnityObjectToWorldNormal(v.normal), normalize(WorldSpaceViewDir(vert)))));
	float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
	weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;
	float layerScale = scale;
	scale /= 1 + (_OutlineSoftness * _ScaleRatioA * scale);
	float bias = (0.5 - weight) * scale - 0.5;
	float outline = _OutlineWidth * _ScaleRatioA * 0.5 * scale;
	float opacity = v.color.a;
	fixed4 face = fixed4(v.color.rgb, opacity) * _FaceColor; face.rgb *= face.a;
	fixed4 oc = _OutlineColor; oc.a *= opacity; oc.rgb *= oc.a;
	o.outline = lerp(face, oc, sqrt(min(1.0, outline * 2)));
	o.face = face;
	layerScale /= 1 + (_UnderlaySoftness * _ScaleRatioC * layerScale);
	float layerBias = (0.5 - weight) * layerScale - 0.5 - (_UnderlayDilate * _ScaleRatioC * 0.5 * layerScale);
	float2 layerOffset = float2(-(_UnderlayOffsetX * _ScaleRatioC) * _GradientScale / _TextureWidth,
	                            -(_UnderlayOffsetY * _ScaleRatioC) * _GradientScale / _TextureHeight);
	o.uv = float4(v.uv0, v.uv0 + layerOffset);
	o.param = half4(scale, bias - outline, bias + outline, bias);
	o.under = half2(layerScale, layerBias);
	return o;
}
fixed4 frag(v2f i) : SV_Target {
	half d = tex2D(_MainTex, i.uv.xy).a * i.param.x;
	half4 c = lerp(i.outline, i.face, saturate(d - i.param.z));
	c *= saturate(d - i.param.y);
#if UNDERLAY_ON
	d = tex2D(_MainTex, i.uv.zw).a * i.under.x;
	c += float4(_UnderlayColor.rgb * _UnderlayColor.a, _UnderlayColor.a) * saturate(d - i.under.y) * (1 - c.a);
#endif
#if UNDERLAY_INNER
	half sd = saturate(d - i.param.z);
	d = tex2D(_MainTex, i.uv.zw).a * i.under.x;
	c += float4(_UnderlayColor.rgb * _UnderlayColor.a, _UnderlayColor.a) * (1 - saturate(d - i.under.y)) * sd * (1 - c.a);
#endif
	return c;
}
ENDCG
		}
	}
	Fallback Off
}
