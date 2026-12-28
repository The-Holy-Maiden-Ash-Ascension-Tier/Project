#ifndef SHENGNV_WEATHERED_INCLUDED
#define SHENGNV_WEATHERED_INCLUDED
// Linear data. RG = signed height gradients biased to 0.5. B = reflectance variation.
// A = mineral density, wood fibre, oxidation or weave wear, depending on the substrate.
sampler2D _Quarry, _Heartwood, _Foundry, _Damask;
float3 reliefVector(float2 offset, float3 axis){
    return axis.y>.7 ? float3(offset.x,0,offset.y) :
           axis.x>axis.z ? float3(0,offset.y,offset.x) : float3(offset,0);
}
float3 planeNormal(float3 n,float3 gradient){
    return normalize(n+gradient-n*dot(n,gradient));
}
// Continuous density on bevels, corners, turned stone and carved faces.
float4 limestone(float3 p,float3 axis,out float3 gradient){
    float3 weight=axis*axis;
    weight*=weight;
    weight/=max(.001,dot(weight,float3(1,1,1)));
    float4 a=tex2D(_Quarry,p.zy);
    float4 b=tex2D(_Quarry,p.xz);
    float4 c=tex2D(_Quarry,p.xy);
    gradient=float3(0,a.g-.5,a.r-.5)*weight.x+
             float3(b.r-.5,0,b.g-.5)*weight.y+float3(c.rg-.5,0)*weight.z;
    return a*weight.x+b*weight.y+c*weight.z;
}
float3 mineralTint(float4 rock,float weather){
    float cool=smoothstep(.22,.71,rock.a*.72+weather*.28);
    return lerp(float3(1.09,1,.91),float3(.88,.957,1.04),cool)*(.475+1.06*rock.b);
}
float3 oakTint(float4 wood){
    return lerp(float3(.64,.64,.59),float3(1.21,1.08,.94),wood.a)*(.33+1.29*wood.b);
}
#endif
