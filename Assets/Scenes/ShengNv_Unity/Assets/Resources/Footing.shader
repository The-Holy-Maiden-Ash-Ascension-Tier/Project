Shader "ShengNv/Hell/Footing" {
 SubShader {
 Tags {"Queue"="Transparent-190" "IgnoreProjector"="True" "RenderType"="Transparent"}
 Pass{
    ZWrite Off Cull Off Blend Zero SrcColor Offset -1,-1
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
    struct app{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
    struct vary{float4 pos:SV_POSITION;float3 uv:TEXCOORD0;};
    vary vert(app v){vary o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=float3(v.uv,v.color.a);return o;}
    half4 frag(vary i):SV_Target {
        half q=saturate(1-dot(i.uv.xy,i.uv.xy));
        half coverage=q*q*(.72+.28*q)*i.uv.z;
        return half4(1-coverage*half3(.98,.958,.896),1);
    }
    ENDCG
 }
 }
}