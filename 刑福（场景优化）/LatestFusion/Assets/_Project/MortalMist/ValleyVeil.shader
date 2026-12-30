Shader "Hidden/ShengNv/ValleyVeil" {
 Properties {
  _MainTex("Scene",2D)="white"{}
  _Field("Density",2D)="gray"{}
 }
 SubShader {
  Cull Off ZWrite Off ZTest Always
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert_img
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex,_Field;
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   #include "../Realism/Contact.cginc"
   float4 _MainTex_TexelSize;
   float3 _Across,_Upward,_Ahead,_Eye;
   float _Density;
   float band(float a,float b,float x,float width){
     return smoothstep(a-width,a,x)*(1-smoothstep(b,b+width,x));
   }
   half4 frag(v2f_img i):SV_Target{
    float2 uv=i.uv;
    half4 col=tex2D(_MainTex,uv);
    #if UNITY_UV_STARTS_AT_TOP
    if(_MainTex_TexelSize.y<0) uv.y=1-uv.y;
    #endif
    float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
    float3 ray=_Ahead+_Across*(uv.x*2-1)+_Upward*(uv.y*2-1);
    float d=min(z*length(ray),126);
    ray=normalize(ray);
    float wild=band(-171,25,_Eye.z,12);
    float house=band(179,197,_Eye.z,2)*band(-42,-25,_Eye.x,3.8);
    float hall=smoothstep(214,221,_Eye.z);
    float ruins=1-smoothstep(-186,-173,_Eye.z);
    float indoor=max(max(hall*.83,ruins*.55),house*.982);
    float sky=smoothstep(_ProjectionParams.z*.94,_ProjectionParams.z*.999,z);
    float fade=smoothstep(3.2,15,d);
    float3 dir=normalize(float3(.36,.59,.72));
    float sun=pow(saturate(dot(ray,dir)),7);
    float horizon=1-smoothstep(.04,.59,abs(ray.y));
    float2 drift=_Time.y*float2(.0031,-.0013);
    float mass=0;
    [unroll]for(int k=0;k<5;k++){
       float3 q=_Eye+ray*(min(d,63)*(.13+.191*k));
       float2 plane=(q.xz+q.y*float2(.32,.54))*.0128;
       float a=tex2Dlod(_Field,float4(plane+drift,0,0)).r;
       float b=tex2Dlod(_Field,float4(plane*2.83-drift*.73,0,0)).g;
       float h=2.24*band(-129,-106,q.z,24)+1.68*band(-17,2,q.z,21);
       float layer=1-smoothstep(.15,3.2,q.y-h+(a-.51)*3.1+(b-.5)*.81);
       mass+=layer*(.16+.84*smoothstep(.28,.72,.74*a+.26*b));
    }
    mass*=.2;
    float air=(.009+.005*wild)*(1-.69*smoothstep(.08,.64,ray.y));
    float pooling=mass*(.028+.047*wild)*min(d,55);
    float amount=1-exp(-max(0,d-3.5)*air*_Density*(1-indoor)-pooling*fade*_Density*(1-indoor));
    amount*=lerp(1,lerp(.34,.91,horizon),sky);
    float3 fog=lerp(float3(.245,.321,.362),float3(.447,.49,.492),.26+horizon*.48);
    fog+=sun*float3(.345,.25,.135)+float3(.088,.077,.057)*mass;
    float3 original=col.rgb*FieldShadow(uv);
    float3 shoulder=max(0,original-.66);
    original=min(original,.66)+shoulder/(1+shoulder*2.35);
    float3 keyLight=float3(.88,.947,1.025);
    original=lerp(original,original*keyLight, .45*(1-indoor));
    float grade=(1-indoor)*(.84+.16*wild);
    float luma=dot(original,float3(.2126,.7152,.0722));
    float3 cool=lerp(original,luma,.13)*float3(.843,.90,.96);
    cool+=float3(.009,.014,.017)*saturate(1-luma*6);
    cool=lerp(cool,original,saturate((original.r-original.b)*1.94)*smoothstep(.3,.72,original.r));
    float3 value=lerp(lerp(original,cool,grade),fog,amount*.89);
    float gray=dot(value,float3(.2126,.7152,.0722));
    value=lerp(value,gray,.087);
    float2 corner=uv-.5;
    float frame=1-.36*dot(corner,corner);
    value=value*frame*(1.09+.075*indoor);
    value+=float3(.004,.005,.006)*saturate(1-gray*6);
    col.rgb=value;
    return col;
   }
   ENDCG
  }
 }
 Fallback Off
}
