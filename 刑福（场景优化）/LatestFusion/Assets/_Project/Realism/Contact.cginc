#ifndef SHENGNV_CONTACT
#define SHENGNV_CONTACT
// Short-range obscurance from linear camera depth. Use a slope bias to leave flat floors clean.
float3 FieldPoint(float2 st){
 float d=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,st));
 return float3((2*st-1)/float2(unity_CameraProjection._m00,unity_CameraProjection._m11),1)*d;
}
float FieldShadow(float2 st){
 float3 p=FieldPoint(st);
 float3 normal=-normalize(cross(ddx(p),ddy(p))+float3(0,0,1e-8));
 if(p.z>66||p.z<.06)return 1;
 float2 radius=.46*float2(unity_CameraProjection._m00,unity_CameraProjection._m11)/max(1.43,p.z);
 float2 dir=float2(.951,.308);
 float amount=0;
 [unroll]for(int k=0;k<12;k++){
   float2 q=st+dir*radius*(.038+.072*k);
   float3 v=FieldPoint(saturate(q))-p;
   float len=max(.001,length(v));
   amount+=saturate((dot(normal,v)-.009)/len-.056)*saturate(1-len*.85);
   dir=float2(-.73737*dir.x-.67549*dir.y,.67549*dir.x-.73737*dir.y);
 }
 return 1-min(.56,amount*.193)*(1-smoothstep(29,66,p.z));
}
#endif
