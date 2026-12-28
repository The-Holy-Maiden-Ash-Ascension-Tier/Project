using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V = UnityEngine.Vector3;
using Q = UnityEngine.Quaternion;

namespace ShengNv.Rendering
{
    // One vertex-coloured draw per visible prop set, with the original physics kept intact.
    public sealed partial class HellAshlightV3
    {
        readonly List<MeshRenderer> replaced = new List<MeshRenderer>();
        void RestoreOriginals()
        {
            foreach(var g in attachedFigures)if(g)Dispose(g);
            attachedFigures.Clear();
            foreach(var r in replaced) if(r) r.forceRenderingOff=false;
            replaced.Clear();
        }
        void Conceal(MeshRenderer r)
        {
            if(!r || r.forceRenderingOff) return;
            replaced.Add(r);
            r.forceRenderingOff=true;
        }
        sealed partial class Carver
        {
            readonly List<V> pos=new List<V>();
            readonly List<V> norm=new List<V>();
            readonly List<Color32> colors=new List<Color32>();
            List<Vector2> grainUV;
            readonly List<int> idx=new List<int>();
            readonly System.Random random;
            readonly bool far;
            static readonly Q I=Q.identity;
            static readonly V Y=V.up;
            static readonly Color32
                ash=new Color32(72,69,69,0), basalt=new Color32(86,89,96,0),
                stone=new Color32(127,122,115,0), chalk=new Color32(159,149,130,0),
                brass=new Color32(179,127,68,227), iron=new Color32(78,75,73,202),
                oak=new Color32(114,72,48,90), charred=new Color32(55,41,33,90),
                cloth=new Color32(116,22,30,54), ember=new Color32(221,78,19,0);
            public Carver(int seed,bool distant=false){random=new System.Random(seed);far=distant;}
            float R(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            static Color32 Tint(Color32 c,float k)=>new Color32((byte)Mathf.Min(255,c.r*k),(byte)Mathf.Min(255,c.g*k),(byte)Mathf.Min(255,c.b*k),c.a);
            static V Rad(float angle)=>new V(Mathf.Cos(angle),0,Mathf.Sin(angle));
            static Q Turn(float a)=>Q.Euler(0,a,0);
            void Poly(V a,V b,V c,Color32 col,V? d=null)
            {
                V n=V.Cross(b-a,c-a);
                if(n.sqrMagnitude<1e-14f)return;
                n/=n.magnitude;
                int j=pos.Count;
                pos.Add(a);pos.Add(b);pos.Add(c);
                idx.Add(j);idx.Add(j+1);idx.Add(j+2);
                if(d.HasValue){pos.Add(d.Value);idx.Add(j);idx.Add(j+2);idx.Add(j+3);}
                for(;j<pos.Count;j++){norm.Add(n);colors.Add(col);}
            }
            // Project timber in its own frame before merging the draw, even for fallen barrels.
            void TimberUV(int first,V p,Q q,V size)
            {
                if(grainUV==null)grainUV=new List<Vector2>();
                while(grainUV.Count<first)grainUV.Add(Vector2.zero);
                Q inv=Q.Inverse(q);
                Vector2 phase=new Vector2(p.x*3.1f+p.z,p.y+.51f*p.z);
                for(int i=first;i<pos.Count;i++){
                    V t=inv*(pos[i]-p), n=inv*norm[i];
                    float x=Mathf.Abs(n.x),y=Mathf.Abs(n.y),z=Mathf.Abs(n.z);
                    Vector2 uv=size.y>=Mathf.Max(size.x,size.z)?
                        (y>.9f?new Vector2(t.x,t.z):new Vector2(x>z?t.z:t.x,t.y)):
                        size.z>=size.x?new Vector2(x>y?t.y:t.x,t.z):new Vector2(z>y?t.y:t.z,t.x);
                    grainUV.Add(phase+uv);
                }
            }
            public Mesh Finish(string label)
            {
                var m=new Mesh{name=label,indexFormat=pos.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};
                m.SetVertices(pos);m.SetNormals(norm);m.SetColors(colors);m.SetTriangles(idx,0);
                if(grainUV!=null){
                    while(grainUV.Count<pos.Count)grainUV.Add(Vector2.zero);
                    m.SetUVs(0,grainUV);
                }
                m.RecalculateBounds();
                if(fabricStart>=0){
                    var flex=new Vector2[pos.Count];
                    for(int i=fabricStart;i<pos.Count;i++)
                        flex[i]=new Vector2(Mathf.Clamp01(-pos[i].y/fabricHeight),0);
                    m.uv=flex;
                    var bounds=m.bounds;bounds.Expand(.68f);m.bounds=bounds;
                }
                return m;
            }
            // Loft successive rings, including undercut lips and recessed joints.
            void Join(V[] bottom,V[] top,Color32 c,bool staves=false)
            {
                for(int i=0;i<bottom.Length;i++){
                    int k=(i+1)%bottom.Length;
                    Poly(bottom[i],top[i],top[k],staves?Tint(c,.78f+.28f*Mathf.Abs(Mathf.Sin(i*17.9f))):c,bottom[k]);
                }
            }
            void Lid(V[] ring,V centre,Color32 c,bool up)
            {
                for(int i=0;i<ring.Length;i++){int j=(i+1)%ring.Length;
                    Poly(centre,ring[up?j:i],ring[up?i:j],c);}
            }
            void Lathe(V p,Q q,Color32 c,int sides,params float[] profile)
            {
                V[] last=null;
                int first=pos.Count;
                for(int t=0;t<profile.Length;t+=2){
                    V[] ring=new V[sides];V center=p+q*(Y*profile[t]);
                    for(int i=0;i<sides;i++)ring[i]=center+q*(Rad(6.283185f*i/sides)*profile[t+1]);
                    if(last!=null)Join(last,ring,c,c.a==90);
                    else Lid(ring,center,Tint(c,.73f),false);
                    if(t==profile.Length-2)Lid(ring,center,c,true);
                    last=ring;
                }
                if(c.a==90)TimberUV(first,p,q,Y);
            }
            void Box(V p,V size,Color32 c,Q q=default,float b=0)
            {
                if(q==default)q=I;
                int first=pos.Count;
                V h=size*.5f;
                b=far?0:Mathf.Min(b,.42f*Mathf.Min(h.x,h.y,h.z));
                V[] last=null;
                for(int k=0;k<4;k++){
                    bool end=k==0||k==3;if(!end && b==0)continue;
                    float x=h.x-(end?b:0),z=h.z-(end?b:0),y=(k<2?-1:1)*(h.y-(end?0:b));
                    var ring=new[]{p+q*new V(-x,y,-z),p+q*new V(x,y,-z),p+q*new V(x,y,z),p+q*new V(-x,y,z)};
                    if(last!=null)Join(last,ring,Tint(c,k==1?.74f:k==2?1:1.13f));
                    if(end) Lid(ring,p+q*(Y*y),c,k==3);
                    last=ring;
                }
                if(c.a==90)TimberUV(first,p,q,size);
            }
            void Beam(V a,V b,float w,float d,Color32 c)
            {
                V axis=(b-a).normalized;
                Q q=Q.LookRotation(axis,Mathf.Abs(axis.y)>.96f?V.forward:Y);
                Box((a+b)*.5f,new V(w,d,V.Distance(a,b)),c,q,.009f);
            }
            void Chip(V p,V size,Color32 c,Q q)
            {
                int count=far?5:7;
                float phase=R(0,6);
                V[] lo=new V[count],mid=new V[count],hi=new V[count];
                V peak=new V(R(-.13f,.13f),.5f,R(-.12f,.12f));
                for(int i=0;i<count;i++){
                    V ray=Rad(phase+i*6.283185f/count+R(-.19f,.19f))*R(.38f,.58f);
                    lo[i]=p+q*V.Scale(size,ray*.84f-Y*.52f);
                    mid[i]=p+q*V.Scale(size,ray+Y*R(-.3f,.1f));
                    hi[i]=p+q*V.Scale(size,ray*R(.45f,.88f)+peak*.76f);
                }
                if(!far){Join(lo,mid,Tint(c,.62f));Join(mid,hi,c);}else Join(lo,hi,c);
                Lid(hi,p+q*V.Scale(size,peak),Tint(c,1.08f),true);
                Lid(lo,p-q*(Y*size.y*.52f),c,false);
            }
            // A chipped outer perimeter, recessed bevel and flat bed. Local front is -Z.
            public void Courses(float width,float height)
            {
                int rows=Mathf.RoundToInt(height/.54f);
                float y=0;
                for(int r=0;r<rows;r++){
                    float y2=r==rows-1?height:height*(r+1f)/rows+R(-.078f,.078f);
                    float x=-width*.5f;
                    while(x<width*.5f-.01f){
                        float x2=x+R(.76f,1.56f);
                        if(x2>width*.5f-.51f)x2=width*.5f;
                        float w=(x2-x)*.5f-.009f,h=(y2-y)*.5f-.009f;
                        float a=R(.02f,.11f),b=R(.015f,.074f),d=R(.018f,.098f),e=R(.016f,.10f);
                        V center=new V((x+x2)*.5f,(y+y2)*.5f,0);
                        V[] outline={new V(-w+a,-h),new V(w-b,-h),new V(w,-h+b),new V(w,h-d),new V(w-d,h),new V(-w+e,h),new V(-w,h-e),new V(-w,-h+a)};
                        float relief=R(.028f,.068f);
                        Color32 col=Tint(r<2?basalt:stone,R(.77f,1.16f));
                        V[] back=new V[8],front=new V[8];
                        for(int i=0;i<8;i++){
                            V v=outline[i];
                            back[i]=center+v+V.forward*.002f;
                            front[i]=center+new V(v.x*(1-R(.009f,.024f)/w),v.y*(1-R(.009f,.024f)/h),-relief);
                        }
                        for(int i=0;i<8;i++){
                            int j=(i+1)%8;
                            Poly(back[i],front[i],front[j],Tint(col,i<=1?.54f:i==4?1.13f:.81f),back[j]);
                            if(i>0&&i<7)Poly(front[0],front[j],front[i],col);
                        }
                        x=x2;
                    }
                    y=y2;
                }
            }
            // Buttress spires, stepped plinths, clustered shafts and a split crimson pennon.
            public void Spire(bool banner,float extra)
            {
                for(int i=0;i<10;i++)
                    Box(new V(0,.42f+.79f*i,-.41f),new V(1.13f-i*.04f,.78f,.99f-i*.035f),Tint(basalt,R(.88f,1.21f)),I,.055f);
                foreach(float h in new[]{.17f,.83f,1.13f,4.84f,5.08f,7.53f,7.88f,8.19f}){
                    float w=h<1?1.54f:h<5?1.36f:1.16f;
                    Box(new V(0,h,-.43f),new V(w,.18f,w-.12f),h==5.08f||h==7.88f?brass:stone,I,.037f);
                }
                for(int s=-1;s<=1;s+=2){
                    V p=new V(.44f*s,0,-.93f);
                    Lathe(p,I,stone,8,.95f,.177f,1.32f,.17f,1.45f,.114f,4.45f,.114f,4.74f,.193f,4.86f,.194f);
                    Lathe(p,I,brass,8,1.42f,.138f,1.53f,.138f);
                    Lathe(p,I,basalt,6,5.11f,.214f,5.43f,.214f,6.18f,.016f);
                }
                V top=new V(0,8.22f,-.41f);
                Lathe(top,I,stone,8,0,.62f,.22f,.5f,.77f,.5f,.91f,.6f,1,.6f);
                Lathe(top,I,basalt,8,1,.555f,1.26f,.448f,2.52f+extra,.096f);
                Lathe(top,I,brass,8,2.39f+extra,.15f,2.58f+extra,.14f,3.2f+extra,.009f);
                for(int j=0;j<4;j++)Lathe(top+Rad(.7854f+j*1.5708f)*.59f,I,stone,5,0,.165f,.59f,.16f,1.57f,.014f);
                if(!banner)return;
                Box(new V(0,7.36f,-1.23f),new V(2.26f,.095f,.095f),brass);
                for(int s=-1;s<=1;s+=2)Beam(new V(s*.43f,7.52f,-.5f),new V(s*.85f,7.36f,-1.23f),.085f,.085f,iron);
                const int N=32;
                V Cloth(float u,float v){
                    float sag=.087f*Mathf.Sin(u*15.708f)*Mathf.Sin(u*15.708f);
                    float wave=.048f*Mathf.Sin(30*u+.44f*v)+.023f*Mathf.Sin(44*u-v);
                    return new V((u-.5f)*1.79f+.027f*v*Mathf.Sin(v*1.41f),7.36f-v-sag,-1.23f+wave-.038f*v);
                }
                float tail=3.67f;
                for(int i=0;i<N;i++){
                    float a=i/(float)N,b=(i+1f)/N;
                    float t=4.98f-2.6f*Mathf.Abs(b-.5f)-R(.02f,.39f);
                    if(i==6||i==21)t-=.61f;
                    t=Mathf.Max(t,3.26f);
                    for(int j=0;j<12;j++){
                        float t0=j*.295f,t1=t0+.295f;
                        float left=j==11?tail:t1,right=j==11?t:t1;
                        Color32 dye=i==1||i==N-2||j==1?brass:Tint(cloth,.91f+.08f*Mathf.Sin(i*.73f)+.065f*Mathf.Cos(j*.54f));
                        V A=Cloth(a,t0),B=Cloth(b,t0),C=Cloth(b,right),D=Cloth(a,left);
                        Poly(A,B,C,dye,D);Poly(D,C,B,dye,A);
                    }
                    tail=t;
                }
                for(int j=0;j<=5;j++)
                    Hoop(new V((j*.2f-.5f)*1.79f,7.36f,-1.23f),Q.Euler(0,0,90),.113f,.102f,.022f,brass,10);
                void Stitch(float x,float v,float u,float y,float width){
                    V At(float f)=>Cloth(.5f+Mathf.Lerp(x,u,f)/1.79f,Mathf.Lerp(v,y,f))+back*.025f;
                    V last=At(0);
                    for(int k=1;k<=10;k++){V pt=At(k*.1f);Bar(last,pt,width,.022f,brass);last=pt;}
                }
                for(int s=-1;s<=1;s+=2){
                    Stitch(0,.61f,s*.43f,1.62f,.042f);
                    Stitch(s*.43f,1.62f,0,2.78f,.042f);
                    Stitch(s*.35f,1.19f,0,2.01f,.029f);
                    Stitch(0,2.61f,s*.265f,3.01f,.026f);
                    Stitch(s*.265f,3.01f,0,3.47f,.026f);
                }
                Stitch(0,.97f,0,3.45f,.053f);
            }
            void Hoop(V p,Q q,float rx,float rz,float gauge,Color32 col,int count)
            {
                V[] last=null;
                for(int i=0;i<=count;i++){
                    V radial=Rad(i*6.283185f/count);
                    V center=p+q*new V(radial.x*rx,0,radial.z*rz);
                    var ring=new V[6];
                    for(int j=0;j<6;j++){
                        V a=Rad(-j*1.04719755f);
                        ring[j]=center+q*((radial*a.x+Y*a.z)*gauge);
                    }
                    if(last!=null)Join(last,ring,col);
                    last=ring;
                }
            }
            public void Chain(float length,bool hanging)
            {
                int n=far?10:Mathf.RoundToInt(length/.134f);
                for(int i=0;i<n;i++){
                    float t=(i+.5f)/n;
                    V p=hanging?new V(length*(t-.5f),1.08f+1.49f*(t-.5f)*(t-.5f),0)
                        :new V(.11f*Mathf.Sin(6*t),.086f,length*(t-.5f));
                    Q q=hanging?Q.Euler(i%2*90,0,(t-.5f)*52):Q.Euler(0,0,i%2*81);
                    float l=length/n*.737f;
                    Hoop(p,q,hanging?l:.062f,hanging?.062f:l,.021f,iron,far?6:10);
                }
            }
            public void Cinders(float size)
            {
                Chip(Y*.09f,new V(size,.32f,size*.77f),ash,I);
                for(int j=0;j<(far?14:94);j++){
                    float t=R(.02f,1.30f);
                    V p=Rad(R(0,6.28f))*size*.54f*t;
                    float w=R(.13f,.46f)*(1.23f-t*.8f);
                    p.y=.13f*Mathf.Max(0,1-t)+w*.138f;
                    Chip(p,new V(w,w*R(.31f,.78f),w*R(.5f,1.32f)),Tint(j%11==3?ember:ash,R(.52f,1.52f)),Turn(j*41));
                }
                for(int j=0;j<7;j++){
                    V p=Rad(j*2.39f)*R(.14f,.73f)+Y*R(.18f,.3f);
                    Q q=Q.Euler(R(-10,10),j*73,6);
                    Box(p,new V(.126f,.123f,R(.67f,1.3f)),charred,q,.025f);
                    if(!far) Box(p+q*new V(.016f,.062f,0),new V(.009f,.006f,.45f),ember,q);
                }
            }
            void Crate(V p,Q q,V size)
            {
                float w=size.x,h=size.y;
                Box(p,size-V.one*.089f,charred,q);
                for(int j=0;j<4;j++){
                    Q rot=q*Turn(j*90);
                    V Face(float x,float y,float z)=>p+rot*new V(x,y,-w*.5f-z);
                    if(!far)for(int i=0;i<5;i++)
                        Box(Face((i-2)*w*.183f,0,-.045f),new V(w*.18f,h-.09f,.056f),Tint(oak,R(.76f,1.19f)),rot,.007f);
                    for(int s=-1;s<=1;s+=2){
                        Box(Face(0,s*(h*.5f-.048f),-.021f),new V(w,.094f,.073f),oak,rot,.012f);
                        Box(Face(s*(w*.5f-.06f),0,.005f),new V(.074f,h,.044f),iron,rot,.008f);
                        if(!far)for(int k=-1;k<=1;k+=2)
                            Lathe(Face(s*(w*.5f-.06f),k*(h*.5f-.048f),.027f),rot*Q.Euler(-90,0,0),brass,6,0,.019f,.014f,.012f);
                    }
                    Box(Face(0,0,-.013f),new V(new Vector2(w-.2f,h-.21f).magnitude,.084f,.064f),Tint(oak,1.17f),rot*Q.Euler(0,0,Mathf.Atan2(h-.21f,w-.2f)*57.296f),.012f);
                }
                if(!far)for(int side=0;side<4;side++){
                    Q rot=q*Turn(side*90);
                    for(int k=-1;k<=1;k+=2){
                        V anchor=p+rot*new V(k*(w*.5f-.092f),h*.5f-.032f,-w*.5f-.025f);
                        Box(anchor,new V(.177f,.086f,.024f),iron,rot,.009f);
                        Lathe(anchor+rot*new V(-k*.047f,0,-.013f),rot*Q.Euler(-90,0,0),iron,7,0,.019f,.009f,.016f,.016f,.004f);
                    }
                }
                if(!far)for(int i=0;i<6;i++)Box(p+q*new V((i-2.5f)*w*.15f,h*.5f-.027f,0),new V(.147f*w,.052f,w-.08f),Tint(oak,R(.8f,1.19f)),q,.007f);
            }
            void Barrel(V p,Q q,float r,float h)
            {
                int n=far?8:18;
                Lathe(p,q,far?oak:charred,n,-h,r*.811f,-.5f*h,r*.927f,0,r*.968f,.5f*h,r*.927f,h,r*.811f);
                if(!far){
                    int first=pos.Count;
                    for(int i=0;i<n;i++){
                        float a=6.283185f*i/n+.007f,b=6.283185f*(i+1)/n-.007f;
                        Color32 c=Tint(oak,.79f+.19f*Mathf.Sin(15.13f*i)+.1f*Mathf.Cos(8*i));
                        V Pt(float t,float angle,float lip)=>p+q*(Y*(h*t)+Rad(angle)*(r*(1-.171f*t*t)-lip));
                        for(int j=0;j<6;j++){
                            float t=j/3f-1,u=(j+1)/3f-1;
                            Poly(Pt(t,a,0),Pt(u,a,0),Pt(u,b,0),c,Pt(t,b,0));
                            Poly(Pt(t,a,.014f),Pt(u,a,.014f),Pt(u,a,0),charred,Pt(t,a,0));
                            Poly(Pt(t,b,0),Pt(u,b,0),Pt(u,b,.014f),charred,Pt(t,b,.014f));
                        }
                        Poly(Pt(1,a,0),Pt(1,a,.036f),Pt(1,b,.036f),c,Pt(1,b,0));
                    }
                    TimberUV(first,p,q,Y);
                    Lathe(p+q*new V(.11f*r,h+.012f,.28f*r),q,charred,10,0,.047f,.012f,.041f);
                }
                foreach(float t in new[]{-.92f,-.48f,.48f,.92f}){
                    float rad=r*(1.045f-t*t*.18f);
                    Lathe(p,q,iron,n,t*h-.032f,rad-.009f,t*h-.025f,rad,t*h+.025f,rad,t*h+.032f,rad-.009f);
                    if(!far)for(int k=0;k<6;k++){
                        V v=Rad(1.0472f*k);
                        Lathe(p+q*(v*rad+Y*(t*h)),q*Q.FromToRotation(Y,v),brass,5,0,.014f,.012f,.008f);
                    }
                }
                if(!far)for(int k=0;k<6;k++){
                    float x=(k-2.5f)*.24f*r;
                    Box(p+q*new V(x,h+.002f,0),new V(.231f*r,.016f,2*Mathf.Sqrt(.58f*r*r-x*x)),Tint(oak,R(.8f,1.24f)),q);
                }
            }
            void Brazier()
            {
                int n=far?8:16;
                Box(Y*.11f,new V(1.14f,.22f,1.14f),basalt,I,.043f);
                Lathe(V.zero,I,stone,8,.21f,.54f,.34f,.54f,.47f,.39f,.55f,.39f,.62f,.282f,1.01f,.282f,1.14f,.44f);
                Lathe(V.zero,I,iron,n,1.1f,.42f,1.19f,.43f,1.39f,.66f,1.455f,.66f);
                Lathe(V.zero,I,brass,n,1.405f,.68f,1.455f,.68f);
                if(far)return;
                foreach(float h in new[]{.335f,.56f,1.013f,1.182f,1.406f})
                    { float rim=h<.4f?.531f:h<1.1f?.332f:h<1.3f?.425f:.672f; Hoop(Y*h,I,rim,rim,h<1.1f?.025f:.017f,brass,24); }
                for(int j=0;j<49;j++){
                    V d=Rad(j*2.39f);
                    float l=.44f*Mathf.Sqrt((j+.5f)/49),rad=R(.122f,.193f);
                    Chip(d*l+Y*(1.641f-.29f*l+R(-.024f,.047f)),new V(rad,rad*.81f,rad),j%4==0?ember:ash,I);
                }
                for(int i=0;i<8;i++){
                    V dir=Rad(i*.785398f);
                    V side=V.Cross(dir,Y);
                    V high=dir*.642f+Y*1.46f, foot=dir*.418f+Y*1.149f;
                    for(int s=-1;s<=1;s+=2){
                        V knee=dir*.575f+Y*1.286f+side*s*.101f;
                        Bar(foot,knee,.035f,.043f,brass);Bar(knee,high,.037f,.043f,brass);
                    }
                    Lathe(high,Q.FromToRotation(Y,dir),brass,8,0,.044f,.058f,.031f,.076f,.012f);
                    Lathe(dir*.281f,I,basalt,6,.58f,.064f,1.05f,.064f);
                    Lathe(dir*.617f,I,iron,5,1.36f,.063f,1.49f,.077f,1.72f,.009f);
                    Chip(dir*.33f+Y*1.46f,new V(.27f,.16f,.24f),ash,I);
                }
            }
            void Cart()
            {
                for(int j=0;j<(far?1:7);j++)
                    Box(new V(0,.78f,far?0:(j-3)*.17f),new V(2.2f,.135f,far?1.18f:.164f),Tint(oak,R(.76f,1.1f)),I,.014f);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<3;i++)
                        Box(new V(s<0?0:.28f,.91f+i*.155f,.58f*s),new V(s<0?2.16f:1.55f-i*.24f,.148f,.074f),Tint(oak,1-i*.11f),I,.012f);
                    Box(new V(1.65f,.61f,.36f*s),new V(1.36f,.118f,.118f),oak,Q.Euler(0,0,-8),.013f);
                    V hub=new V(s*.62f,.55f,-.72f);
                    Q q=Q.Euler(90,0,0);
                    Hoop(hub,q,.504f,.504f,.052f,oak,far?10:24);
                    if(!far)Hoop(hub,q,.55f,.55f,.017f,iron,24);
                    Lathe(hub,q,iron,10,-.13f,.106f,.12f,.106f);
                    for(int i=0;i<(far?3:6);i++)Box(hub,new V(1,.051f,.048f),oak,Q.Euler(0,0,i*(far?60:30)),.007f);
                    for(int j=-1;j<=1;j++)Box(new V(j*.89f,.96f,s*.625f),new V(.075f,.72f,.046f),iron,I,.008f);
                }
            }
            void Ossuary()
            {
                for(int i=0;i<3;i++){
                    V p=new V(.39f*(i-1),.18f,i==1?0:.29f);
                    Q q=Q.Euler(10,R(-46,46),R(-17,17));
                    Lathe(p,q,chalk,far?6:11,-.15f,.073f,-.073f,.127f,.061f,.147f,.129f,.102f,.15f,.042f);
                    if(far)continue;
                    for(int s=-1;s<=1;s+=2){
                        Lathe(p+q*new V(.057f*s,-.013f,-.124f),q*Q.Euler(-90,0,0),charred,8,-.012f,.044f,.017f,.037f);
                        Box(p+q*new V(.04f*s,-.126f,-.084f),new V(.077f,.052f,.06f),chalk,q,.008f);
                    }
                    for(int j=0;j<5;j++)Box(p+q*new V((j-2)*.023f,-.09f,-.113f),new V(.018f,.035f,.023f),chalk,q);
                }
                for(int i=0;i<(far?3:10);i++){
                    V p=Rad(i*2.39f)*R(.29f,.83f)+Y*.046f;
                    Lathe(p,Q.Euler(90,R(0,180),0),Tint(chalk,R(.67f,.98f)),6,-.27f,.045f,-.207f,.022f,.21f,.022f,.26f,.049f);
                }
            }
            public void Prop(string kind,Transform root)
            {
                if(kind=="Prop_HellBrazier"){Brazier();return;}
                if(kind=="Prop_BrokenCart"){Cart();return;}
                if(kind=="Prop_BonePile"){Ossuary();return;}
                if(kind=="Prop_ChainPost"){
                    Chain(3,true);
                    for(int s=-1;s<=1;s+=2){
                        V p=V.right*s*1.6f;
                        Lathe(p,I,basalt,far?6:10,0,.343f,.151f,.343f,.233f,.29f,.279f,.29f,.342f,.22f,1.28f,.214f,1.37f,.303f,1.51f,.31f);
                        if(!far){
                            foreach(float y in new[]{.208f,.346f,1.28f,1.418f}){
                                float rad=y<.27f||y>1.3f?.296f:.22f;
                                Hoop(p+Y*y,I,rad,rad,.024f,brass,12);
                            }
                            for(int i=0;i<8;i++){
                                V off=Rad(i*.785398f);
                                Lathe(p+off*.216f,I,stone,5,.329f,.045f,.456f,.036f,1.178f,.031f,1.283f,.053f);
                                Lathe(p+off*.324f+Y*1.58f,Q.FromToRotation(Y,off),brass,6,0,.039f,.033f,.025f);
                            }
                        }
                        Lathe(p,I,iron,8,1.46f,.34f,1.65f,.34f,1.72f,.21f,2.1f,.012f);
                    }
                    Hoop(Y*.82f,Q.Euler(90,0,0),.141f,.24f,.038f,brass,12);
                    return;
                }
                foreach(Transform t in root){
                    V p=t.localPosition,s=t.localScale; Q q=t.localRotation;
                    if(t.name.StartsWith("Crate_")) Crate(p,q,s);
                    if(t.name.StartsWith("Barrel_")&&!t.name.Contains("Hoop"))Barrel(p,q,s.x*.5f,s.y);
                    if(t.name.StartsWith("Debris_"))Box(p,s,oak,q,.014f);
                    if(t.name.StartsWith("Rock_")||t.name.StartsWith("Chunk_")){
                        Chip(p,s,Tint(basalt,R(.68f,1.28f)),q);
                        if(!far && s.y>1.14f){
                            for(int k=0;k<8;k++){
                                V outward=Rad(k*.785398f);
                                V centre=p+q*V.Scale(s,outward*R(.287f,.416f)-Y*R(.054f,.302f));
                                V scale=new V(s.x*R(.19f,.42f),s.y*R(.37f,.86f),s.z*R(.18f,.39f));
                                Chip(centre,scale,Tint(basalt,R(.69f,1.27f)),q*Q.Euler(R(-9,9),k*45,R(-12,12)));
                            }
                        }
                        if(!far)for(int j=0;j<12;j++){
                            float w=R(.052f,.32f);
                            Chip(Rad(j*2.39f)*s.x*R(.31f,.93f)+new V(p.x,w*.19f,p.z),new V(w,w*.61f,w*1.14f),Tint(stone,R(.51f,1.06f)),I);
                        }
                    }
                }
            }
            public void Mouldings(float width,float height,float depth,bool westRooms=false)
            {
                for(int s=-1;s<=1;s+=2){
                    float z=s*(depth*.5f+.027f);
                    Box(new V(0,height*.5f-.38f,z),new V(width,.165f,.155f),stone,I,.023f);
                    int n=Mathf.Max(1,Mathf.RoundToInt(width/5));
                    for(int i=0;i<n;i++){
                        float x=width*((i+.5f)/n-.5f);
                        // Terminate the west wall's end bays beside the corner bookshelves.
                        // A regular five-metre bay here would put the last pier through the cot.
                        if(westRooms&&(i==0||i==n-1))x=Mathf.Sign(x)*(width*.5f-.85f);
                        Box(new V(x,-.1f,z),new V(.61f,height-.2f,.34f),basalt,I,.032f);
                        Box(new V(x,height*.5f-.74f,z),new V(.81f,.25f,.53f),stone,I,.04f);
                        if(!far)for(int j=0;j<2;j++)
                            Lathe(new V(x+(j-.5f)*.38f,0,z+s*.17f),I,stone,6,-height*.5f,.088f,height*.5f-1.11f,.088f,height*.5f-.86f,.162f);
                    }
                }
            }
            // The late district and its abbey share a stonecutters' vocabulary.
            // 115 = recess, 135 = lit glass. All ornaments face local -Z.
            static readonly Color32 voidTint=new Color32(27,22,25,115),
                amberGlass=new Color32(225,153,84,135), ruby=new Color32(174,68,43,135),
                lapis=new Color32(81,122,137,135), slate=new Color32(67,74,89,0);
            static V XY(float a)=>new V(Mathf.Cos(a),Mathf.Sin(a),0);
            static readonly V back=V.back;
            void Bar(V a,V b,float w,float depth,Color32 c)
            {
                V v=b-a;
                Box((a+b)*.5f,new V(w,v.magnitude+.007f,depth),c,Q.FromToRotation(Y,v.normalized));
            }
            // Closed wedge, with bevelled arris and a hairline joint between voussoirs.
            void Arch(V p,float r,float jamb,float rise,float w,float depth,Color32 c,bool fill=false)
            {
                int n=far?4:(r>1.3f?13:7);
                if(fill)Box(p+Y*jamb*.5f,new V(2*r+.02f,jamb,.05f),voidTint);
                foreach(int s in new[]{-1,1}){
                    Box(p+new V(s*(r+w*.5f),jamb*.5f,0),new V(w,jamb,depth),c,I,w*.1f);
                    V Point(float t,float d)=>p+new V(s*(r+d)*(1-t*t),jamb+(rise+d*1.24f)*t,0);
                    for(int j=0;j<n;j++){
                        float f=(s<0?j:j+1)/(float)n, g=(s<0?j+1:j)/(float)n;
                        V a=Point(f,0), b=Point(g,0), d=Point(f,w), e=Point(g,w);
                        if(fill)Poly(p+jamb*Y,a,b,voidTint);
                        V z=back*depth*.5f;
                        Color32 col=Tint(c,.97f+.11f*Mathf.Sin(3.71f*j+s));
                        Poly(a+z,d+z,e+z,col,b+z);
                        Poly(a-z,a+z,b+z,Tint(c,.6f),b-z);
                        Poly(d+z,d-z,e-z,c,e+z);
                        if(far)continue;
                        V lip=z+back*(.085f*w);
                        V A=V.Lerp(a,d,.14f), B=V.Lerp(b,e,.14f), D=V.Lerp(d,a,.14f), E=V.Lerp(e,b,.14f);
                        Poly(A+lip,D+lip,E+lip,Tint(col,1.15f),B+lip);
                        Poly(a+z,A+lip,B+lip,Tint(col,.72f),b+z);
                        Poly(D+lip,d+z,e+z,col,E+lip);
                        Poly(a+z,d+z,D+lip,col,A+lip);
                        Poly(B+lip,E+lip,e+z,col,b+z);
                    }
                    if(!far)Box(p+new V(s*(r+w*.5f),jamb,0),new V(w*1.37f,w*.62f,depth*1.36f),chalk,I,w*.1f);
                }
            }
            // Individual coloured lights set in a lead lattice.
            void Lights(V p,float r,float j,int pattern)
            {
                Color32 c=pattern==0?voidTint:pattern==1?amberGlass:pattern==2?ruby:lapis;
                int count=Mathf.CeilToInt(j/(r*.71f));
                float row=j/count;
                for(int s=-1;s<=1;s+=2){
                    V origin=p+V.right*s*.49f*r;
                    float a=.39f*r;
                    V X=V.right*a;
                    for(int i=0;i<count;i++){
                        V u=origin+Y*(i*row);
                        V l=u-X,b=u+X,tl=l+Y*row,tr=b+Y*row,m=u+Y*(.5f*row);
                        float heat=.43f+.41f*Mathf.Sin(Mathf.PI*(i+.54f)/count);
                        if(pattern==0)heat=.69f;
                        Color32 accent=pattern==0?voidTint:pattern==1?ruby:amberGlass;
                        Color32 band=Tint(i%4==1?accent:c,heat*.76f);
                        Poly(l,tl,m,Tint(c,heat*(s<0?.71f:1)));
                        Poly(m,tr,b,Tint(c,heat*(s<0?1:.71f)));
                        Poly(l,m,b,band);
                        Poly(tl,tr,m,Tint(i%4==0?accent:c,heat*.87f));
                    }
                    V edge=origin+Y*j, tip=edge+Y*(.53f*r);
                    Poly(edge-X,tip,edge+X,Tint(c,.49f));
                    if(!far){
                        for(int k=-1;k<=1;k+=2)
                            Bar(origin+X*k+back*.016f,edge+X*k+back*.016f,.027f*r,.026f,brass);
                        for(int i=1;i<count;i+=2){
                            V boss=origin+Y*(i*row)+back*.04f;
                            Box(boss,new V(.134f*r,.134f*r,.046f),brass,Q.Euler(0,0,45));
                        }
                    }
                }
            }
            void Balcony(V p,int type)
            {
                float half=type==1?1.39f:3.74f;
                Box(p+back*.42f,new V(half*2+.16f,.19f,.99f),basalt,I,.031f);
                for(int s=-1;s<=1;s+=2){
                    V edge=p+V.right*(s*half);
                    Bar(edge+Y*.91f,edge+Y*.91f+back*.92f,.066f,.07f,iron);
                    Bar(edge-Y*.72f,edge+back*.79f,.14f,.155f,stone);
                    Lathe(edge+back*.9f,I,brass,6,0,.089f,.94f,.065f,1.04f,.093f,1.24f,.004f);
                }
                V rail=p+back*.9f;
                for(int k=0;k<2;k++)Box(rail+Y*(.21f+.7f*k),new V(half*2,.067f,.077f),iron);
                int n=type==1?8:20;
                if(far)n/=2;
                for(int i=0;i<n;i++){
                    V post=rail+V.right*(half*((i+.5f)*2/n-1));
                    Bar(post,post+Y*.9f,.041f,.041f,iron);
                    if(!far){
                        for(int s=-1;s<=1;s+=2){
                            V bud=post+Y*.54f+V.right*(s*.144f);
                            Bar(post+Y*.25f,bud,.026f,.044f,iron);
                            Bar(bud,post+Y*.85f,.026f,.044f,iron);
                        }
                        Box(post+Y*.54f+back*.016f,new V(.084f,.084f,.06f),brass,Q.Euler(0,0,45));
                    }
                }
            }
            void Lantern(V p)
            {
                V hook=p+back*.54f;
                Bar(p,hook+back*.12f,.048f,.06f,iron);
                Bar(p-Y*.4f,hook,.043f,.038f,iron);
                Box(p-Y*.196f,new V(.121f,.51f,.056f),iron,I,.012f);
                Lathe(hook,I,iron,6,-.89f,.008f,-.79f,.104f,-.75f,.186f,-.7f,.177f,-.33f,.175f,-.31f,.218f,-.17f,.057f,0,.029f);
                Lathe(hook,I,Tint(amberGlass,1.26f),6,-.686f,.179f,-.349f,.179f);
                for(int j=0;j<6;j++){
                    V pin=hook+Rad(j*Mathf.PI/3)*.174f;
                    Bar(pin-Y*.72f,pin-Y*.32f,.026f,.027f,brass);
                }
                Hoop(hook-Y*.478f,I,.173f,.173f,.012f,iron,6);
            }
            public void Lancet(V p,float r,float h,int pattern,bool open=false)
            {
                float j=h-r*1.46f, w=.19f*r+.037f;
                Arch(p,r,j,h-j,w,w*2.7f,stone,!open);
                Box(p-Y*w*.48f,new V(2*r+3.5f*w,w,w*3.5f),basalt,I,.027f);
                if(far && open)return;
                V pane=p+back*.035f;
                if(!open)Lights(pane,r,j,pattern);
                V lead=p+back*(w*.64f);
                Bar(lead,lead+Y*j,w*.58f,w*.6f,basalt);
                for(int s=-1;s<=1;s+=2){
                    V tip=lead+new V(s*r*.5f,j+.64f*r,0);
                    Bar(lead+Y*j,tip,w*.35f,w*.52f,basalt);
                    Bar(tip,lead+new V(s*r,j,0),w*.35f,w*.52f,basalt);
                }
                if(far)return;
                V jewel=lead+Y*(j+r*.83f);
                Lathe(jewel,Q.Euler(-90,0,0),pattern==0?iron:pattern==3?ruby:amberGlass,8,-.012f,r*.18f,.008f,r*.18f);
                Hoop(jewel,Q.Euler(90,0,0),r*.22f,r*.22f,w*.21f,brass,10);
                int rows=Mathf.CeilToInt(j/(r*.71f));
                for(int k=0;k<rows;k++){
                    V low=lead+Y*(k*j/rows)+back*.018f;
                    for(int s=-1;s<=1;s+=2){
                        V shift=V.right*s*r;
                        Bar(low+(k%2==0?shift:V.zero),low+(k%2==0?V.zero:shift)+Y*(j/rows),w*.145f,w*.14f,iron);
                        Bar(low+(k%2!=0?shift:V.zero),low+(k%2!=0?V.zero:shift)+Y*(j/rows),w*.145f,w*.14f,iron);
                    }
                }
                Arch(p+back*.026f,r+w*1.02f,j,h-j+w*1.24f,w*.36f,w*1.45f,basalt);
            }
            void Wheel(V p,float r,bool preserve)
            {
                Q plane=Q.Euler(90,0,0);
                if(!preserve)Lathe(p,plane,voidTint,32,-.04f,r,.1f,r);
                Hoop(p,plane,r,r,r*.084f,stone,far?20:48);
                Hoop(p+back*.04f,plane,r*.87f,r*.87f,r*.028f,brass,32);
                for(int i=0;i<12;i++){
                    float a=i*Mathf.PI/6;
                    V u=XY(a),v=XY(a+Mathf.PI/2),mid=p+back*.063f;
                    V hub=mid+u*(preserve?.64f:.21f)*r;
                    V high=mid+u*r*.87f;
                    V shoulder=V.Lerp(hub,high,.62f), delta=v*r*.123f;
                    Color32 c=(i%3==0?amberGlass:i%3==1?lapis:ruby);
                    Poly(hub,shoulder+delta,high,c,shoulder-delta);
                    if(!far){
                        for(int s=-1;s<=1;s+=2){
                            Bar(hub,shoulder+delta*s,r*.029f,.065f,brass);
                            Bar(shoulder+delta*s,high,r*.033f,.07f,stone);
                        }
                        Lathe(p+u*r+back*r*.08f,plane,brass,6,-.035f,r*.052f,.05f,r*.062f);
                    }
                }
                if(!preserve)Lathe(p+back*.083f,plane,amberGlass,12,-.017f,r*.164f,.018f,r*.164f);
                Hoop(p+back*.08f,plane,r*(preserve?.655f:.19f),r*(preserve?.655f:.19f),r*.036f,stone,24);
            }
            void Portal(V p)
            {
                Arch(p,.86f,2.14f,1.12f,.235f,.55f,stone,true);
                Arch(p+back*.085f,1.11f,2.14f,1.42f,.094f,.36f,chalk);
                for(int i=0;i<12;i++){
                    float x=(i-5.5f)*.143f;
                    Color32 board=Tint(oak,.68f+.32f*Mathf.Abs(Mathf.Cos(15*i)));
                    V Edge(float xx)=>p+new V(xx,2.14f+1.12f*Mathf.Sqrt(1-Mathf.Abs(xx)/.86f),-.094f);
                    V a=p+new V(x-.069f,0,-.094f),b=a+V.right*.138f;
                    V c=Edge(x-.069f),d=Edge(x+.069f);
                    int boardFirst=pos.Count;
                    Poly(a,c,d,board,b);
                    Poly(a+V.forward*.029f,c+V.forward*.029f,c,Tint(board,.55f),a);
                    Poly(b,d,d+V.forward*.029f,Tint(board,1.23f),b+V.forward*.029f);
                    TimberUV(boardFirst,p+V.right*x,I,new V(.14f,3.3f,.03f));
                }
                Arch(p+back*.115f,.807f,2.14f,1.026f,.065f,.071f,charred);
                if(far)return;
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<3;i++){
                        V a=p+new V(s*.497f,.37f+.81f*i,-.126f);
                        Box(a,new V(.73f,.079f,.071f),iron,I,.012f);
                        Box(a-V.right*s*.31f,new V(.135f,.135f,.06f),brass,Q.Euler(0,0,45));
                        for(int k=0;k<3;k++)Lathe(a+V.right*s*(.21f*k-.14f)+back*.035f,Q.Euler(-90,0,0),brass,5,0,.027f,.025f,.012f);
                    }
                    V knob=p+new V(s*.18f,1.42f,-.139f);
                    Lathe(knob,Q.Euler(-90,0,0),brass,8,-.04f,.091f,.035f,.055f,.065f,.025f);
                    Hoop(knob-Y*.09f+back*.067f,Q.Euler(90,0,0),.079f,.108f,.015f,brass,13);
                }
                Box(p+Y*.05f+back*.17f,new V(2.42f,.14f,.62f),basalt,I,.023f);
            }
            void Finial(V p,float u)
            {
                Lathe(p,I,basalt,far?5:8,0,.49f*u,.24f*u,.5f*u,.34f*u,.32f*u,1.31f*u,.3f*u,1.38f*u,.43f*u,1.61f*u,.4f*u,3.8f*u,.018f*u);
                if(far)return;
                Lathe(p,I,brass,8,1.5f*u,.41f*u,1.56f*u,.41f*u,1.65f*u,.35f*u,1.7f*u,.38f*u);
                for(int s=-1;s<=1;s+=2)
                    Bar(p+new V(s*.33f,1.55f,0)*u,p+new V(s*.48f,2.1f,0)*u,.097f*u,.13f*u,stone);
            }
            public void Dwelling(float h,int type,int foundation)
            {
                float z=-4.53f-type*.042f, y=h+.47f, peak=2.7f+type*.54f, span=5.17f;
                V P(float x,float v,float d=0)=>new V(x,v,z-d);
                Box(P(0,h*.5f,-.265f),new V(9.98f,h,.515f),ash);
                Box(P(0,.27f),new V(10,.5f,.3f),basalt,I,.052f);
                Box(P(0,3.91f),new V(10.03f,.23f,.31f),stone,I,.038f);
                Box(P(0,3.75f),new V(10,.12f,.29f),charred);
                Box(P(0,h-.07f),new V(10.2f,.32f,.44f),basalt,I,.038f);
                Box(P(0,h+.19f),new V(10.24f,.2f,.53f),stone,I,.021f);
                if(foundation>0){
                    // Continue the stone shell below the raised building to hide the
                    // downhill gap. The walkable ramp and perimeter wall stay intact.
                    Box(P(0,-1.535f,-4.24f),new V(9.97f,3.10f,8.43f),ash);
                    for(int i=0;i<3;i++){
                        float b=-.18f-.36f*i;
                        if(far)Box(P(0,b,.005f),new V(9.97f,.355f,.105f),basalt);
                        else for(int j=0;j<8;j++){
                            float x=(j-3.5f)*1.246f;
                            Box(P(x,b,.009f),new V(1.235f,.352f,.113f),Tint(basalt,.92f+.12f*Mathf.Cos(j*5.2f+i*3.1f)),I,.023f);
                        }
                    }
                    if(foundation==2){
                        // Shallow steps meet the slope progressively, so the downhill
                        // end of the threshold is supported even at the steepest entry.
                        Box(P(0,-.115f,.391f),new V(2.49f,.207f,.98f),stone,I,.024f);
                        Box(P(0,-.379f,.484f),new V(2.58f,.398f,1.22f),basalt,I,.032f);
                    }
                }
                Portal(P(0,0,.155f));
                if(type>0)Balcony(P(0,4,.17f),type);
                if(!far)Lantern(P(type==2?-1.57f:1.57f,2.95f,.154f));
                float upper=h-4.91f;
                Lancet(P(0,4.27f,.135f),.69f,upper,type==1?3:1);
                V ridge=new V(0,y+peak,0);
                for(int s=-1;s<=1;s+=2){
                    V eave=new V(0,y,s*span);
                    V dir=(eave-ridge).normalized;
                    Q q=Q.Euler(s*Mathf.Atan2(peak,span)*Mathf.Rad2Deg,0,0);
                    float len=V.Distance(eave,ridge);
                    Box((ridge+eave)*.5f,new V(10.55f,.21f,len),slate,q);
                    Box(eave,new V(10.65f,.24f,.28f),charred,I,.032f);
                    if(!far)for(int j=0;j<15;j++){
                        V row=ridge+dir*((j+.63f)*len/15)+q*Y*.108f;
                        Box(row,new V(10.52f,.048f,len/15),Tint(slate,.84f+.24f*Mathf.Cos(j*2.7f)),q*Q.Euler(s*6,0,0));
                    }
                    V corner=V.right*s*5.045f;
                    V a=corner+new V(0,y,-span),b=corner+ridge,d=corner+new V(0,y,span);
                    Poly(a,b,d,basalt); Poly(a,d,b,basalt);
                    Bar(a,b,.21f,.22f,stone);Bar(b,d,.21f,.22f,stone);
                    float wx=s*(type==1?2.75f:3.06f);
                    Lancet(P(wx,1.05f,.135f),.58f,2.3f,(type+s+1)%3);
                    Lancet(P(wx,4.27f,.135f),.56f,upper,s<0?1:type);
                    Box(P(s*4.68f,h*.5f,.076f),new V(.49f,h,.42f),basalt,I,.044f);
                    if(far)continue;
                    for(int j=0;j<11;j++)Box(P(s*4.68f,(j+.5f)*h/11,.18f),new V(j%2==0?.62f:.42f,h/11-.024f,.32f),Tint(stone,R(.72f,1.07f)),I,.032f);
                    for(int j=0;j<5;j++){
                        V support=P(s*(.55f+j*1.01f),h-.29f,.19f);
                        Bar(support-Y*.36f,support+back*.34f,.134f,.146f,oak);
                        Box(support+back*.21f,new V(.17f,.19f,.72f),charred);
                    }
                    Bar(P(s*1.66f,4.02f,.135f),P(s*1.66f,h,.135f),.16f,.18f,charred);
                    Bar(P(s*1.66f,h-1.11f,.13f),P(s*.57f,h-.15f,.13f),.135f,.14f,oak);
                    for(int k=0;k<2;k++){
                        V shutter=P(wx+s*.971f,1.99f,.147f);
                        Box(shutter+V.right*(k-.5f)*.196f,new V(.19f,1.71f,.108f),Tint(oak,.62f+k*.14f),I,.016f);
                        Box(shutter+Y*(k-.5f)*1.12f+back*.083f,new V(.42f,.081f,.08f),iron);
                    }
                }
                Box(ridge,new V(10.7f,.28f,.34f),basalt,I,.068f);
                V stack=new V(type==1?-3.5f:3.78f,y,1.55f);
                Box(stack+Y*(peak+.91f)*.5f,new V(.85f,peak+.91f,.92f),basalt,I,.05f);
                Box(stack+Y*(peak+.82f),new V(1.02f,.22f,1.12f),stone);
                for(int k=-1;k<=1;k+=2)Lathe(stack+Y*(peak+.93f)+V.right*k*.22f,I,ash,7,0,.17f,.42f,.15f,.48f,.19f,.59f,.19f);
                float rise=type==0?1.39f:2.32f;
                V top=P(0,y+rise,.56f),left=P(-1.7f,y-.28f,.56f),right=P(1.7f,y-.28f,.56f);
                Poly(left,top,right,basalt);
                for(int s=-1;s<=1;s+=2){
                    V basePt=s<0?left:right;
                    Q angle=Q.Euler(0,0,-s*Mathf.Atan2(rise+.28f,1.7f)*Mathf.Rad2Deg);
                    Box((basePt+top)*.5f+V.forward*1.67f,new V(V.Distance(basePt,top),.21f,3.48f),slate,angle);
                    Bar(basePt,top,.185f,.31f,stone);
                }
                if(type>0)Wheel(P(0,y+.42f,.62f),.55f,false);
                Finial(top,.47f);
            }

            public void Sconce()
            {
                Box(new V(0,0,.056f),new V(.29f,.52f,.098f),iron,I,.029f);
                Box(new V(0,0,.09f),new V(.36f,.36f,.06f),brass,Q.Euler(0,0,45),.02f);
                V p=new V(0,0,.49f);
                Bar(new V(0,-.12f,.07f),p-Y*.12f,.077f,.083f,iron);
                Bar(new V(0,-.29f,.043f),p-Y*.114f,.041f,.047f,brass);
                Lathe(p,I,iron,9,-.31f,.012f,-.18f,.077f,-.11f,.052f,.21f,.042f,.32f,.16f,.37f,.174f,.395f,.13f);
                Lathe(p,I,brass,10,.12f,.063f,.18f,.061f,.2f,.08f,.226f,.068f);
                if(far)return;
                for(int i=0;i<8;i++){
                    V dir=Rad(i*Mathf.PI/4);
                    V lip=p+Y*.51f+dir*.175f;
                    Bar(p+dir*.103f+Y*.262f,lip,.022f,.028f,iron);
                    Lathe(lip,I,brass,5,0,.026f,.069f,.003f);
                    Chip(p+Y*.4f+dir*.093f,new V(.09f,.074f,.085f),i%3==0?ruby:ash,I);
                }
                Hoop(p+Y*.465f,I,.168f,.168f,.014f,brass,16);
                for(int s=-1;s<=1;s+=2){
                    Lathe(new V(0,s*.18f,.108f),Q.Euler(90,0,0),brass,6,0,.044f,.053f,.023f);
                    if(s<0)Hoop(new V(0,-.013f,.245f),Q.Euler(0,0,90),.113f,.124f,.015f,iron,12);
                    Bar(new V(s*.069f,.15f,.114f),new V(s*.17f,.31f,.125f),.026f,.029f,brass);
                }
            }
            void Pier(V p,float h,float r)
            {
                Lathe(p,I,basalt,far?6:10,0,1.48f*r,.48f,1.48f*r,.67f,1.21f*r,.94f,r,h-.65f,r,h-.22f,1.42f*r,h,1.42f*r);
                if(far)return;
                for(int k=0;k<6;k++){
                    V offset=Rad(Mathf.PI*k/3)*r;
                    Lathe(p+offset,I,stone,6,.45f,.34f*r,.8f,.3f*r,.95f,.22f*r,h-.75f,.22f*r,h-.32f,.36f*r);
                }
                foreach(float band in new[]{.72f,h*.52f,h-.43f})
                    Lathe(p,I,brass,12,band-.085f,r*1.27f,band-.032f,r*1.33f,band+.045f,r*1.33f,band+.089f,r*1.26f);
            }
            public void Abbey()
            {
                V P(float x,float y,float z=-.87f)=>new V(x,y,z);
                for(int k=0;k<4;k++)
                    Arch(P(0,0,-.8f-.18f*k),2.02f+.225f*k,3.98f,1.29f+.279f*k,.224f,.53f,k%2==0?stone:basalt);
                Wheel(P(0,8.17f,-.89f),1.55f,false);
                Box(P(0,10),new V(17.6f,.37f,.91f),basalt,I,.075f);
                Box(P(0,10.26f),new V(17.8f,.19f,.99f),stone,I,.04f);
                Arch(P(0,11.31f,-1.03f),2.14f,5.51f,3.91f,.28f,.47f,stone,true);
                Wheel(P(0,18.3f,-1.19f),1.14f,false);
                for(int s=-1;s<=1;s+=2){
                    if(!far){
                        Lantern(P(s*3.15f,3.8f,-1.84f));
                        for(int n=0;n<3;n++){
                            float x=s*(4.22f+n*1.04f);
                            Arch(P(x,.26f,-.88f),.36f,.61f,.48f,.091f,.26f,stone,true);
                            Box(P(x,.76f,-1.03f),new V(.212f,.212f,.093f),brass,Q.Euler(0,0,45));
                        }
                    }
                    Pier(P(s*3.13f,0,-1.26f),9.78f,.42f);
                    Pier(P(s*7.51f,0,-1.17f),10.57f,.74f);
                    Finial(P(s*7.51f,10.49f,-1.17f),1.97f);
                    Finial(P(s*3.17f,10.11f,-1.23f),.82f);
                    Lancet(P(s*5.26f,1.65f),1.04f,6.51f,3);
                    Lancet(P(s*1.01f,11.5f,-1.19f),.8f,5.57f,2);
                    Pier(P(s*2.85f,10.37f,-.96f),11.47f,.33f);
                    Lancet(P(s*1.09f,22.58f,-.34f),.73f,3.65f,1);
                    Box(P(s*12.52f,15.92f,5.49f),new V(12.76f,.37f,1.04f),stone,I,.047f);
                    for(int i=0;i<3;i++){
                        float x=s*(7.22f+5.25f*i);
                        Pier(P(x,0,5.12f),15.72f,.52f);
                        Finial(P(x,15.87f,5.12f),1.39f);
                        if(i==2)continue;
                        Lancet(P(x+s*2.63f,3.38f,5.33f),1.29f,10.98f,i==0?2:3);
                    }
                    if(far)continue;
                    for(int i=0;i<7;i++){
                        V seat=P(s*(3.92f+i*.41f),9.63f,-1.06f);
                        Box(seat,new V(.25f,.42f,.42f),stone,I,.043f);
                    }
                    for(int i=0;i<3;i++){
                        V shoe=P(s*(2.14f+i*.225f),0,-1.28f-.18f*i);
                        Lathe(shoe,I,i==1?chalk:stone,8,0,.135f,.46f,.14f,.57f,.088f,3.65f,.088f,3.89f,.163f,4.02f,.14f);
                    }
                    Bar(P(0,6.46f,-1.56f),P(s*2.95f,4.28f,-1.56f),.154f,.21f,brass);
                }
                for(int k=0;k<3;k++)Box(P(0,21.64f+.22f*k,-.78f),new V(6.7f+k*.25f,.2f,.62f+.09f*k),k==1?stone:basalt,I,.03f);
                if(!far)for(int i=-7;i<=7;i++)Box(P(i*.4f,10.74f,-.98f),new V(.22f,.62f,.34f),stone,I,.04f);
            }
            public void Rib(bool byKeeper)
            {
                for(int s=-1;s<=1;s+=2){
                    // The west springer is over the study doorway. Carry it on a stepped corbel.
                    if(byKeeper&&s<0){
                        Pier(new V(-17.03f,0,KeeperOffset),8.56f,.58f);
                        for(int k=0;k<4;k++){
                            Box(new V(-17.03f,7.636f+.223f*k,KeeperOffset-.152f*k),
                                new V(1.33f,.236f,1.29f+.315f*k),k==2?brass:basalt,I,.034f);
                        }
                    }else Pier(new V(s*17.03f,0,0),8.56f,.58f);
                    V Point(float u,float dz)=>new V(s*17.03f*(1-u*u),8.45f+7.26f*u,u*dz);
                    for(int k=-1;k<=1;k++){
                        int n=far?7:15;
                        float w=k==0?.45f:.275f;
                        for(int i=0;i<n;i++){
                            V a=Point(i/(float)n,k*4.68f), b=Point((i+1f)/n,k*4.68f);
                            Bar(a,b,w,.436f,k==0?stone:basalt);
                            if(!far && k==0)Bar(a-Y*.181f,b-Y*.181f,.129f,.16f,chalk);
                        }
                    }
                }
                Box(new V(0,15.74f,0),new V(.48f,.45f,9.42f),basalt);
                Lathe(new V(0,15.14f,0),I,brass,8,0,.13f,.26f,.57f,.62f,.46f);
            }
            // The threshold keeps its original glow, trigger and pillars.
            public void ReliquaryFrame()
            {
                V p=back*.35f;
                Arch(p,1.66f,2.38f,1.56f,.31f,.58f,basalt);
                Arch(p+back*.125f,1.59f,2.38f,1.49f,.077f,.36f,brass);
                Arch(p+back*.053f,1.99f,2.38f,1.97f,.145f,.35f,chalk);
                for(int s=-1;s<=1;s+=2){
                    V foot=new V(s*2.23f,0,-.35f);
                    Pier(foot,4.52f,.344f);
                    Finial(foot+Y*4.52f,.76f);
                    Bar(foot+Y*4.36f,p+Y*5.73f,.21f,.31f,stone);
                    // Recessed spandrels close the gap around the old rectangular upper corners.
                    for(int i=0;i<9;i++){
                        V Point(float f)=>new V(s*1.67f*(1-f*f),2.38f+1.56f*f,-.11f);
                        V a=Point((i+(s>0?1:0))/9f),b=Point((i+(s>0?0:1))/9f);
                        Poly(a,new V(a.x,4.15f,a.z),new V(b.x,4.15f,b.z),basalt,b);
                    }
                }
                // A solid tympanum conceals the straight luminous lintel, even from the side.
                Box(new V(0,4.245f,-.319f),new V(4.41f,.59f,.121f),basalt,I,.027f);
                Poly(new V(-2.2f,4.51f,-.354f),new V(0,5.74f,-.354f),new V(2.2f,4.51f,-.354f),stone);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<3;i++){
                        V bud=new V(s*(.87f+.366f*i),4.37f-.083f*i,-.435f);
                        Box(bud,new V(.184f,.184f,.079f),brass,Q.Euler(0,0,45));
                    }
                }
                Wheel(p+Y*4.91f+back*.089f,.475f,false);
            }
            public void NarthexRib()
            {
                for(int s=-1;s<=1;s+=2){
                    Pier(new V(s*7.48f,0,0),5.41f,.39f);
                    V Point(float t)=>new V(s*7.48f*(1-t*t),5.2f+t*4.64f,0);
                    for(int j=0;j<10;j++){
                        V a=Point(j*.1f),b=Point((j+1)*.1f);
                        Bar(a,b,.334f,.39f,stone);
                        if(!far)Bar(a-Y*.118f,b-Y*.118f,.154f,.159f,basalt);
                    }
                }
                Lathe(Y*9.39f,I,brass,8,0,.07f,.33f,.39f,.55f,.34f);
            }
            public void Chandelier()
            {
                Lathe(V.zero,I,iron,8,-.52f,0,-.14f,.18f,.26f,.18f,.61f,.07f,4.24f,.043f);
                Hoop(V.zero,I,1.62f,1.62f,.118f,iron,24);
                Hoop(Y*.108f,I,1.64f,1.64f,.042f,brass,24);
                for(int i=0;i<12;i++){
                    V dir=Rad(Mathf.PI*i/6),p=dir*1.62f;
                    if(i%3==0){Bar(p,Y*2.18f,.041f,.052f,brass);Bar(p,V.zero,.082f,.1f,iron);}
                    Candle(p,.43f+i%3*.065f);
                }
            }
            void Candle(V p,float h)
            {
                h=Mathf.Max(.234f,h);
                if(!far)Lathe(p,I,brass,10,0,.088f,.04f,.074f,.108f,.031f,.143f,.084f,.156f,.094f);
                var wax=new Color32(231,191,126,111);
                Lathe(p,I,wax,far?6:11,.143f,.052f,h-.028f,.05f,h,.046f);
                if(!far){
                    for(int k=0;k<3;k++){
                        V a=Rad(k*2.39f+.373f)*.047f;
                        float j=Mathf.Lerp(.154f,h,.27f+.22f*k);
                        Rod(p+a+Y*j,p+a+Y*h,.011f,.015f,wax,5);
                    }
                    Rod(p+Y*h,p+Y*(h+.044f),.006f,.005f,charred,5);
                }
                Lathe(p+Y*(h+.027f),I,new Color32(255,169,74,135),8,0,.009f,.023f,.024f,.061f,.021f,.112f,.004f);
            }
            public void Sanctuary()
            {
                Arch(new V(0,0,45.42f),3.48f,7.19f,1.61f,.16f,.44f,chalk);
                Wheel(new V(0,12,45.78f),3.29f,true);
                Arch(new V(0,0,45.57f),3.09f,7.19f,1.12f,.33f,.54f,stone);
                for(int s=-1;s<=1;s+=2){
                    Pier(new V(s*3.98f,0,45.53f),15.67f,.42f);
                    for(int i=0;i<3;i++){
                        float x=s*(6.73f+i*4.07f);
                        Lancet(new V(x,3.57f,45.71f),1.37f,10.87f,i==1?3:2);
                    }
                }
            }
            public void Standard(bool rack)
            {
                if(rack){
                    for(int s=-1;s<=1;s+=2){
                        Box(new V(.62f*s,.31f,0),new V(.139f,.61f,.41f),oak,I,.021f);
                        Box(new V(.62f*s,.096f,0),new V(.164f,.12f,.47f),iron,I,.014f);
                    }
                    Box(new V(0,.55f,0),new V(1.53f,.122f,.164f),oak,I,.026f);
                    for(int k=-1;k<=1;k++){
                        Q q=Q.Euler(0,0,k*6+2);
                        V root=new V(k*.55f,0,.129f);
                        Lathe(root,q,oak,7,0,.042f,2.38f,.031f);
                        Lathe(root,q,brass,7,2.12f,.048f,2.29f,.056f,2.34f,.038f);
                        Lathe(root,q,stone,4,2.34f,.033f,2.452f,.107f,2.84f,.001f);
                        if(!far)for(int j=0;j<7;j++)Lathe(root,q,j%3==0?brass:charred,6,.86f+.058f*j,.048f,.912f+.058f*j,.046f);
                    }
                    return;
                }
                Lathe(V.zero,I,basalt,8,0,.36f,.18f,.31f,.29f,.18f,.44f,.14f);
                Lathe(V.zero,I,iron,8,.35f,.078f,3.55f,.054f);
                Lathe(V.zero,I,brass,6,3.32f,.11f,3.4f,.061f,3.6f,.139f,3.97f,.006f);
                Bar(new V(-.13f,3.16f,0),new V(1.23f,3.16f,0),.079f,.08f,brass);
                V Fold(int i,float v)=>new V(.16f+.081f*i,3.12f-v*(1.12f+.21f*Mathf.Sin(8*i)+.1f*Mathf.Cos(5*i)),.056f*Mathf.Sin(i*1.35f+.72f*v)+v*v*.103f);
                for(int i=0;i<10;i++){
                    if(!far&&i%2==0)Hoop(new V(.19f+.081f*i,3.13f,0),Q.Euler(0,0,90),.093f,.071f,.015f,iron,8);
                    for(int j=0;j<6;j++){
                        V a=Fold(i,j/6f),b=Fold(i+1,j/6f),c=Fold(i+1,(j+1)/6f),d=Fold(i,(j+1)/6f);
                        Color32 col=i==0||i==9||j==0||j==2&&i>=3&&i<=6||j==3&&(i==4||i==5)?brass:cloth;
                        Poly(a,b,c,col,d);Poly(a,d,c,col,b);
                    }
                }
            }

            // The iron screen sits inside the original gate's recess. Its luminous backing remains intact.
            public void FurnaceGate()
            {
                Box(new V(0,2.214f,2.15f),new V(2.176f,3.664f,.184f),new Color32(93,39,22,147),I,.035f);
                Arch(new V(0,.37f,1.912f),.946f,2.17f,1.366f,.274f,.348f,basalt);
                if(!far){
                    for(int i=0;i<42;i++){
                        V loc=new V(R(-1.04f,1.04f),R(.44f,.755f),R(1.19f,1.99f));
                        float a=R(.12f,.44f);
                        Chip(loc,new V(a,.72f*a,a),i%4==0?ash:new Color32(71,52,43,153),Turn(2.39f*i));
                    }
                }
                Arch(new V(0,.39f,.104f),1.524f,4.76f,2.77f,.372f,.61f,basalt);
                Arch(new V(0,.39f,-.187f),1.88f,4.76f,3.21f,.112f,.29f,brass);
                Arch(new V(0,.39f,.144f),1.478f,4.76f,2.67f,.103f,.31f,iron);
                foreach(int s in new[]{-1,1}){
                    V bowl=new V(s*3.55f,0,0);
                    Lathe(bowl,I,basalt,8,0,.689f,.19f,.689f,.29f,.562f,.59f,.562f,.69f,.642f,.812f,.44f,1.02f,.367f,1.24f,.52f,1.47f,.54f);
                    Lathe(bowl,I,brass,12,1.38f,.568f,1.47f,.561f);
                    for(int i=0;i<9;i++){
                        V loc=bowl+Rad(i*.698132f)*.48f;
                        Lathe(loc,I,iron,5,1.28f,.081f,1.53f,.072f,1.78f,.006f);
                        if(!far)Chip(bowl+Rad(i*2.4f)*.22f+Y*1.574f,new V(.218f,.155f,.18f),ash,I);
                    }
                    V pillar=new V(s*2.6f,0,-.013f);
                    for(int i=0;i<3;i++){
                        V loc=pillar+new V((i-1)*.349f,0,i==1?-.115f:0);
                        Lathe(loc,I,i==1?stone:basalt,far?6:10,
                            1.65f,.253f,1.98f,.244f,2.16f,.158f,6.98f,.15f,7.28f,.213f,7.43f,.24f,7.64f,.17f);
                        if(!far)foreach(float h in new[]{2.13f,3.67f,6.94f,7.29f})
                            Lathe(loc,I,brass,10,h-.042f,.21f,h+.043f,.21f);
                    }
                    for(int i=0;i<4;i++){
                        Box(pillar+new V(0,.34f+i*.41f,-.014f),new V(1.95f-i*.082f,.396f,.36f),i==1?ash:stone,I,.045f);
                        Box(pillar+new V(0,7.61f+i*.184f,-.031f),new V(1.31f+i*.17f,.17f,.416f),i%2==0?basalt:stone,I,.028f);
                    }
                    Finial(pillar+new V(.49f*s,10.43f,.094f),1.53f);
                    if(!far){
                        for(int i=-2;i<=2;i++){
                            V basePt=pillar+new V(i*.272f,1.99f,-.155f);
                            Lathe(basePt,I,iron,5,-.51f,.056f,.083f,.06f,.34f,.004f);
                        }
                        V a=pillar+new V(s*.97f,0,.016f);
                        Lathe(a,I,basalt,8,1.66f,.238f,2.14f,.22f,2.32f,.11f,7.73f,.11f,8.35f,.261f,8.56f,.241f);
                        for(int k=0;k<4;k++){
                            V x=new V(s*(.55f+k*.535f),8.83f,-.12f);
                            Arch(x,.202f,.409f,.252f,.063f,.11f,brass,true);
                        }
                    }
                }
                for(int k=-4;k<=4;k++){
                    V foot=new V(k*.304f,0,.789f);
                    Lathe(foot,I,iron,far?5:8,.37f,.101f,.61f,.056f,5.42f,.056f,5.56f,.103f,6.36f,.007f);
                    if(!far)foreach(float h in new[]{1.13f,2.18f,3.27f,4.39f})
                        Box(foot+Y*h+back*.051f,new V(.188f,.182f,.098f),brass,Q.Euler(0,0,45),.013f);
                }
                if(far)return;
                for(int k=0;k<4;k++){
                    float y=1.13f+1.092f*k;
                    Box(new V(0,y,.728f),new V(3.21f,.094f,.087f),iron,I,.015f);
                    for(int j=-4;j<4;j++){
                        V root=new V(j*.304f,y,.705f);
                        V crown=root+Y*.989f+V.right*.152f;
                        Bar(root,crown,.037f,.043f,iron);
                        Bar(root+V.right*.304f,crown,.037f,.043f,iron);
                    }
                }
                foreach(float h in new[]{8.64f,9.78f,10.01f,10.41f}){
                    Box(new V(0,h,-.072f),new V(8.81f,.177f,.531f),h<10?basalt:stone,I,.038f);
                    for(int i=-12;i<=12;i++)Box(new V(i*.345f,h-.118f,-.163f),new V(.19f,.144f,.291f),i%3==0?brass:basalt,I,.016f);
                }
                V seal=new V(0,9.222f,-.35f);
                Box(seal,new V(1.09f,1.09f,.25f),basalt,Q.Euler(0,0,45),.049f);
                for(int k=0;k<8;k++){
                    V dir=XY(k*.785398f);
                    Bar(seal+back*.175f,seal+back*.143f+dir*(k%2==0?.615f:.324f),.062f,.071f,brass);
                }
                Hoop(seal+back*.14f,Q.Euler(90,0,0),.38f,.38f,.039f,brass,24);
                Lathe(seal,Q.Euler(-90,0,0),amberGlass,8,.164f,.13f,.241f,.045f);
                Wheel(new V(0,11.816f,.135f),1.136f,false);
                for(int k=-3;k<=3;k++){
                    float h=14.32f-Mathf.Abs(k)*.628f;
                    V foot=new V(.839f*k,h,1.37f);
                    Lathe(foot,I,basalt,8,-.25f,.433f,.13f,.423f,.26f,.31f,.68f,.338f,.82f,.41f,2.71f,.018f);
                    Lathe(foot,I,brass,8,.66f,.412f,.768f,.43f,.844f,.398f);
                }
            }

            // Low broken lips and a cooled basalt skin instead of the uniformly luminous sphere.
            public void Crust(float rx,float rz,float h)
            {
                int count=far?16:36;
                var skin=new Color32(68,47,38,153);
                V[] rim=new V[count], inner=new V[count], lower=new V[count];
                for(int k=0;k<count;k++){
                    float a=6.283185f*k/count;
                    float r=R(.88f,1.05f)+.067f*Mathf.Sin(3*a)+.043f*Mathf.Sin(7*a+.97f);
                    V ray=V.Scale(Rad(a),new V(rx,1,rz));
                    rim[k]=ray*r+Y*R(-.024f,.026f);
                    lower[k]=ray*r*1.04f-Y*(h+.058f);
                    inner[k]=ray*(r*.54f)+Y*R(.047f,.071f);
                    if(!far && k%4!=0){
                        float scale=R(.14f,.38f)*Mathf.Min(rx,1.36f);
                        Chip(rim[k]+Y*.015f,new V(scale,scale*R(.62f,.98f),scale*R(.85f,1.51f)),Tint(basalt,R(.68f,1.14f)),Turn(-a*57.296f));
                    }
                }
                Join(lower,rim,ash);
                Join(rim,inner,skin);
                Lid(inner,Y*.085f,skin,true);
                if(!far)for(int j=0;j<14;j++){
                    float scale=R(.12f,.33f)*Mathf.Min(rx,rz);
                    V ray=Rad(j*2.39996f)*R(.16f,.84f);
                    V p=V.Scale(ray,new V(rx,0,rz))+Y*.058f;
                    Chip(p,new V(scale,scale*.33f,scale*1.06f),Tint(ash,R(.73f,1.18f)),Turn(j*153f));
                }
            }

            // Stone returns, shaft collars and lobed tracery on the recessed courtyard windows.
            public void BlindWindow(float half,float h)
            {
                float spring=h*.60f;
                foreach(int side in new[]{-1,1}){
                    V foot=new V(side*(half-.176f),0,-.224f);
                    Lathe(foot,I,basalt,far?6:9,.421f,.208f,.618f,.203f,.727f,.154f,.771f,.122f,spring-.215f,.106f,spring-.121f,.175f,spring,.196f);
                    if(far)continue;
                    float line=half-.176f;
                    V last=foot+Y*spring;
                    for(int j=1;j<=16;j++){
                        float f=j/16f;
                        V a=new V(side*line*(1-Mathf.Pow(f,1.22f)),spring+(h-spring-.193f)*f,-.243f);
                        Bar(last,a,.075f,.079f,stone);last=a;
                    }
                    foreach(float y in new[]{.761f,spring-.206f}){
                        Lathe(foot,I,brass,9,y-.024f,.157f,y+.023f,.157f);
                    }
                    V a0=new V(side*.637f,.431f,-.136f);
                    Lathe(a0,I,stone,7,0,.172f,.171f,.167f,.283f,.099f,spring-.819f,.097f,spring-.726f,.132f,spring-.647f,.103f);
                    {
                        V a=a0+Y*(spring-.742f)+V.right*(side*.04f);
                        V b=a+new V(-side*.654f,.497f,0);
                        Bar(a,b,.055f,.071f,brass);

                    }
                }
                if(far)return;
                V centre=new V(0,spring+.413f,-.194f);
                Q plane=Q.Euler(90,0,0);
                Hoop(centre,plane,.517f,.517f,.043f,stone,24);
                Hoop(centre,plane,.408f,.408f,.017f,brass,24);
                for(int j=0;j<6;j++){
                    V ring=centre+XY(j*1.04719755f)*.259f;
                    Hoop(ring,plane,.128f,.128f,.024f,brass,9);
                }
                Lathe(centre,Q.Euler(-90,0,0),ruby,9,0,.112f,.07f,.077f,.148f,.014f);
                for(int j=-4;j<=4;j++){
                    Box(new V(j*.29f,.461f,-.202f),new V(.279f,.148f,.353f),Tint(basalt,R(.77f,1.28f)),I,.018f);
                }
            }

            // One near and one distant mesh per rock cluster. The underlying collision is unmodified.
            public void Crags(Transform source)
            {
                if(source.name.StartsWith("Prop_SulfurVent")){
                    Lathe(V.zero,I,new Color32(49,72,73,122),far?9:17,.054f,.51f,.133f,.486f,.174f,.307f,.181f,.114f);
                    if(!far)for(int j=0;j<20;j++){
                        V dir=Rad(j*2.39996f);
                        float r=R(.066f,.178f);
                        V root=dir*R(.319f,.452f)+Y*.136f;
                        Chip(root,new V(r,.61f*r,r),Tint(stone,R(.67f,1.22f)),Turn(j*33));
                        if(j%3==0)Lathe(root,Q.FromToRotation(Y,Y+dir*.42f),new Color32(139,123,72,0),5,0,.056f,.124f,.033f,.214f,.002f);
                    }
                }
                foreach(Transform t in source){
                    bool molten=t.name.StartsWith("Molten_");
                    if(!(molten||t.name.StartsWith("Rim_")||t.name.StartsWith("Crust_")||t.name.StartsWith("Pool_Rock_")))continue;
                    V p=t.localPosition, dims=t.localScale;
                    Q q=t.localRotation;
                    if(molten){
                        Chip(p,dims,new Color32(65,49,41,153),q);
                        if(!far)for(int j=0;j<4;j++){
                            V spot=Rad(j*1.571f+.26f)*R(.21f,.54f)*dims.x;
                            Chip(p+spot+Y*.018f,dims*R(.25f,.53f),Tint(basalt,R(.72f,1.05f)),q);
                        }
                    }else{
                        Chip(p,dims*1.23f,Tint(basalt,R(.74f,1.13f)),q);
                        if(far)continue;
                        for(int j=0;j<7;j++){
                            V spot=Rad(j*2.39f)*R(.36f,.81f)*dims.x;
                            V piece=dims*R(.16f,.56f);
                            Chip(new V(p.x,piece.y*.206f,p.z)+spot,piece,Tint(j==2?chalk:ash,R(.73f,1.16f)),q*Turn(51*j));
                        }
                    }
                }
            }

            public void Stake()
            {
                if(!far){
                    foreach(float y in new[]{.51f,.69f,1.48f,1.69f,3.62f,4.24f,4.93f,5.87f,6.06f}){
                        Lathe(V.zero,I,iron,24,y-.071f,.516f,y-.055f,.542f,y+.055f,.542f,y+.071f,.516f);
                        for(int i=0;i<12;i++){
                            V dir=Rad(i*.523599f);
                            Lathe(Y*y+dir*.54f,Q.FromToRotation(Y,dir),brass,6,0,.026f,.018f,.022f,.027f,.009f);
                        }
                    }
                    for(int i=0;i<8;i++){
                        V dir=Rad(i*.785398f);
                        Lathe(dir*.512f,I,iron,6,5.86f,.087f,6.27f,.096f,6.42f,.073f,6.94f,.005f);
                        Lathe(dir*.51f,I,brass,6,6.29f,.112f,6.36f,.111f);
                    }
                    for(int i=0;i<21;i++){
                        V dir=Rad(i*2.39996f);
                        float r=R(.71f,1.29f);
                        Chip(dir*r+Y*.453f,new V(.33f,.21f,.31f),i%4==0?ember:ash,I);
                    }
                    for(int i=0;i<16;i++){
                        Q q=Turn(22.5f*i);
                        V root=q*new V(0,.46f,-1.41f);
                        Bar(root,root+q*new V(0,.63f,.22f),.055f,.067f,iron);
                        Lathe(root+q*new V(0,.58f,.21f),I,brass,6,0,.063f,.096f,.051f,.265f,.003f);
                    }
                }
                for(int i=0;i<16;i++){
                    Q q=Turn(i*22.5f);
                    Box(q*new V(0,3.31f,-.471f),new V(.182f,5.63f,.077f),Tint(oak,R(.55f,1.0f)),q,.011f);
                }
                Lathe(V.zero,I,iron,16,6.12f,.54f,6.27f,.54f,6.44f,.38f,6.53f,.31f);
                Lathe(V.zero,I,brass,8,6.49f,.267f,6.73f,.172f,7.36f,.013f);
                for(int i=0;i<20;i++){
                    Q q=Turn(18*i);
                    Box(q*new V(0,.26f,-1.47f),new V(.45f,.46f,.321f),Tint(basalt,R(.7f,1.2f)),q,.041f);
                    if(!far)Box(q*new V(0,.306f,-1.642f),new V(.131f,.131f,.036f),brass,q*Q.Euler(0,0,45),.006f);
                }
                for(int i=0;i<12;i++)
                    Box(Rad(.524f*i)*.89f+Y*.55f,new V(.183f,.208f,1.02f),charred,Q.Euler(6,-30*i,7),.025f);
                for(int s=-1;s<=1;s+=2){
                    Box(new V(s*.96f,4.6f,0),new V(.186f,.4f,.42f),iron,I,.042f);
                    Hoop(new V(s*.94f,4.27f,0),Q.Euler(90,0,0),.13f,.204f,.029f,brass,14);
                    if(!far)for(int j=0;j<(s<0?9:5);j++)
                        Hoop(new V(s*.94f,4.02f-j*.143f,0),Q.Euler(90,90*(j%2),0),.059f,.104f,.019f,iron,10);
                }
            }
        }

        void BuildCinderCourt()
        {
            if(!darkStone.HasProperty("_Mineral"))return;
            var shared=new Material(darkStone){name="Cinder Court | flint, oak, iron",hideFlags=HideFlags.DontSave,enableInstancing=true};
            materials.Add(shared);
            shared.SetFloat("_Craft",1);
            shared.SetFloat("_Paving",0);
            shared.SetVector("_Course",new Vector4(2,2,0,0));
            RaiseEclipse(shared);
            var library=new Dictionary<string,Mesh[]>();
            int seed=7834;
            bool Place(string key,V at,Q rotation,V scale,System.Action<Carver> carve,bool facade=false)
            {
                if(!library.TryGetValue(key,out var pair)){
                    pair=new Mesh[facade?1:2];
                    ++seed;
                    for(int i=0;i<pair.Length;i++){
                        var builder=new Carver(seed,i==1);
                        carve(builder);
                        pair[i]=Keep(builder.Finish(key+(i==0?" detail":" distant")));
                        if(pair[i].vertexCount==0)return false;
                        pair[i].UploadMeshData(true);
                    }
                    library.Add(key,pair);
                }
                var g=Part(key,generated.transform);
                g.transform.SetPositionAndRotation(at,rotation);
                g.transform.localScale=scale;
                var group=g.AddComponent<LODGroup>();
                var levels=new LOD[pair.Length];
                for(int i=0;i<pair.Length;i++){
                    var sub=Part(i==0?"Carved":"Silhouette",g.transform);
                    RenderMesh(sub,pair[i],shared,true);
                    var mr=sub.GetComponent<MeshRenderer>();
                    mr.lightProbeUsage=LightProbeUsage.Off;
                    if(facade || i>0 || key.StartsWith("Chain"))mr.shadowCastingMode=ShadowCastingMode.Off;
                    float ratio=facade ? (key.StartsWith("Vigil") ? .042f : .133f) : (i==0 ? .104f : .012f);
                    if(key.StartsWith("Dwelling"))ratio=i==0?.44f:.042f;
                    if(key.StartsWith("Facade"))ratio=.245f;
                    if(key.StartsWith("Tracery"))ratio=i==0?.188f:.065f;
                    if(key.StartsWith("Vault")||key=="Reredos"||key=="Reliquary")ratio=i==0?.46f:.06f;
                    if(key=="Westwork"||key=="Narthex blocks")ratio=.155f;
                    levels[i]=new LOD(ratio,new Renderer[]{mr});
                }
                group.SetLODs(levels);group.RecalculateBounds();
                return true;
            }
            var up=V.up;
            var one=V.one;
            Q Turn(float degrees)=>Q.Euler(0,degrees,0);
            void Wall(V p,float yaw,float w,float h)
            {
                int count=Mathf.CeilToInt(w/9.3f);
                float span=w/count; Q q=Turn(yaw);
                for(int j=0;j<count;j++){
                    V origin=p+q*V.right*((j+.5f)*span-w*.5f);
                    Place("Ashlar "+w+" "+h+" "+(j%3),origin,q,one,c=>c.Courses(span,h),true);
                }
            }
            void Tower(V p,float yaw,bool drape,float tip)
            {
                Place("Vigil "+drape+" "+tip,p,Turn(yaw),one,c=>c.Spire(drape,tip),true);
            }
            foreach(int s in new[]{-1,1}){
                Wall(new V(14.15f*s,0,23),0,18.3f,7.5f);
                Wall(new V(23*s,0,0),90*s,46,7.5f);
                Wall(new V(5*s,0,29),90*s,12,7.5f);
                Tower(new V(5.58f*s,0,23),0,true,1.81f);
                Tower(new V(11*s,0,23),0,false,.35f);
                Tower(new V(17*s,0,23),0,true,.96f);
                foreach(float z in new[]{-19f,-12.5f,-6f,6f,12.5f,19f})
                    Tower(new V(23*s,0,z),90*s,Mathf.Abs(z)==12.5f,Mathf.Abs(z)==19?1.32f:.12f);
                Tower(new V(11*s,0,-23),180,true,.35f);
                Tower(new V(17*s,0,-23),180,false,.96f);
            }
            Wall(new V(0,0,-23),180,46.6f,7.5f);
            void Tracery(V anchor,float yaw,float radius,float height){
                Place("Tracery "+radius,anchor,Turn(yaw),one,c=>c.BlindWindow(radius,height));
            }
            foreach(float x in new[]{-19.9f,8f,19.9f})Tracery(new V(x,0,22.94f),0,1.61f,5.93f);
            foreach(float x in new[]{-14f,14f})Tracery(new V(x,0,22.94f),0,1.94f,6.18f);
            foreach(int side in new[]{-1,1})foreach(float z in new[]{-15.75f,-9.25f,9.25f,15.75f})
                Tracery(new V(22.94f*side,0,z),90*side,1.575f,5.45f);
            Place("Execution dais",V.zero,Q.identity,one,c=>c.Stake());
            string[] keys={"Prop_CrateStack","Prop_BarrelGroup","Prop_BonePile","Prop_BrokenCart","Prop_ChainPost","Prop_Rubble_A","Prop_Rubble_B","Rocks_Hell_A","Rocks_Hell_B","Rocks_Hell_C","Prop_HellBrazier"};
            foreach(var root in gameObject.scene.GetRootGameObjects()){
                if(root==gameObject)continue;
                foreach(var t in root.GetComponentsInChildren<Transform>(false)){
                    string id=t.name;
                    if(id.StartsWith("H_") && t.Find("Geometry_Body") is Transform body && t.Find("Geometry_Door") is Transform door){
                        float h=body.localScale.y;
                        int type=Mathf.Abs(Mathf.RoundToInt(t.position.x*2+t.position.z*5))%3;
                        Q facing=t.rotation*Turn(door.localPosition.x>0?-90:90);
                        // Shared mesh variants for level, raised and hillside entries.
                        float lift=t.localPosition.y;
                        int foundation=lift<.01f?0:(lift<2.79f?2:1);
                        if(Place("Dwelling "+h+" "+type+" "+foundation,t.position,facing,t.lossyScale,c=>c.Dwelling(h,type,foundation))){
                            Place("Facade "+h+" "+type,t.position+facing*V.back*(4.53f+.042f*type),facing,t.lossyScale,c=>c.Courses(9.98f,h),true);
                            foreach(Transform piece in t)if(piece.name=="Geometry_Win" || piece==door)Conceal(piece.GetComponent<MeshRenderer>());
                        }
                    }
                    if(id=="Portal_HellToMortal")
                        Place("Threshold",t.position,t.rotation,t.lossyScale,c=>c.ReliquaryFrame());
                    if(id=="OldChurch_Complete"){
                        void AbbeyPart(string key,V at,float yaw,System.Action<Carver> carve,bool thin=false)=>
                            Place(key,t.TransformPoint(at),t.rotation*Turn(yaw),t.lossyScale,carve,thin);
                        foreach(float z in new[]{.86f,3.04f,5.22f})
                            AbbeyPart("Porch ribs",new V(0,0,z),0,c=>c.NarthexRib());
                        AbbeyPart("Reliquary",V.zero,0,c=>c.Abbey());
                        AbbeyPart("Reredos",V.zero,0,c=>c.Sanctuary());
                        foreach(int s in new[]{-1,1}){
                            AbbeyPart("Narthex blocks",new V(s*5,0,-.62f),0,c=>c.Courses(6,10),true);
                            AbbeyPart("Westwork",new V(s*12,0,5.69f),0,c=>c.Courses(12,16),true);
                        }
                        for(int k=0;k<4;k++){
                            AbbeyPart("Choir window",new V(17.53f,6.42f,13+10*k),90,c=>c.Lancet(V.zero,1.52f,7.88f,3,false));
                            AbbeyPart("Blind arcade",new V(-17.54f,6.42f,13+10*k),-90,c=>c.Lancet(V.zero,1.52f,7.88f,k%2+1));
                        }
                        for(int k=0;k<5;k++){
                            float z=8.1f+9.32f*k;
                            AbbeyPart(k==2?"Vault over study":"Vault",new V(0,0,z),0,c=>c.Rib(k==2));
                            if(k%2==1)AbbeyPart("Twelve lights",new V(0,11.27f,z),0,c=>c.Chandelier());
                        }
                    }
                    bool rack=id.StartsWith("Prop_WeaponRack");
                    if(rack||id.StartsWith("Prop_BannerPole")||id=="Prop_HellTorch"){
                        bool torch=id=="Prop_HellTorch";
                        if(Place(torch?"Votive":rack?"Lances":"Standard",t.position,t.rotation,t.lossyScale,c=>{
                            if(torch)c.Sconce();else c.Standard(rack);
                        }))foreach(Transform piece in t)if(!torch||(piece.name!="Flame"&&piece.name!="Embers"))Conceal(piece.GetComponent<MeshRenderer>());
                    }
                    if(id.StartsWith("Prop_SulfurVent")||id.StartsWith("LavaCluster_")||id=="LavaCracks_Hell"){
                        bool vent=id.StartsWith("Prop_SulfurVent");
                        string tag=vent?"Sulphur rim":id+" crust";
                        if(Place(tag,t.position,t.rotation,t.lossyScale,c=>c.Crags(t))){
                            foreach(Transform piece in t){
                                string part=piece.name;
                                if(part.StartsWith("Molten_")||part.StartsWith("Rim_")||part.StartsWith("Crust_")||part.StartsWith("Pool_Rock_"))
                                    Conceal(piece.GetComponent<MeshRenderer>());
                            }
                        }
                    }
                    if(id.StartsWith("Pool_Dome_")||id.StartsWith("Pool_Blob_")){
                        var r=t.GetComponent<MeshRenderer>();
                        if(r && r.sharedMaterial && r.sharedMaterial.name=="lava_glow"){
                            var ext=r.bounds.extents;
                            if(Place("Crust "+id,r.bounds.center,Q.identity,one,c=>c.Crust(ext.x,ext.z,ext.y)))Conceal(r);
                        }
                    }
                    if(id=="Gate_Hell" && t.Find("Pillar_S") is Transform pier){
                        var facing=Turn(-90);
                        var origin=pier.position+new V(1.55f,-4.75f,2.6f);
                        Place("Gate archivolts",origin,facing,one,c=>c.FurnaceGate());
                    }
                    if(id=="BurningGround_Hell"){
                        foreach(Transform piece in t){
                            var mr=piece.GetComponent<MeshRenderer>();if(!mr)continue;
                            V p=piece.position; p.y=t.position.y;
                            if(piece.name.StartsWith("AshPile_")){
                                if(Place(piece.name,p,Q.identity,one,c=>c.Cinders(piece.localScale.x)))Conceal(mr);
                            }else if(piece.name.StartsWith("Chain_")){
                                V dir=V.ProjectOnPlane(piece.up,up);
                                if(Place(piece.name,p,dir.sqrMagnitude>.001f?Q.LookRotation(dir):Q.identity,one,c=>c.Chain(2*piece.localScale.y,false)))Conceal(mr);
                            }
                        }
                    }
                    if((id.StartsWith("W_")||id.StartsWith("Side_Wall_")) && t.TryGetComponent<MeshRenderer>(out var wallRenderer)){
                        V s=t.lossyScale;
                        float width=Mathf.Max(s.x,s.z), depth=Mathf.Min(s.x,s.z);
                        if(depth>.1f && depth<1.1f && s.y>3 && width>3){
                            Q q=t.rotation*Turn(s.x>s.z?0:90);
                            bool westRooms=id=="Side_Wall_W";
                            Place((westRooms?"West gallery ":"Gallery ")+s.ToString("F3"),t.position,q,one,c=>c.Mouldings(width,s.y,depth,westRooms));
                        }
                    }
                    if(!(id.StartsWith("Prop_")||id.StartsWith("Rocks_Hell_")))continue;
                    foreach(string k in keys){
                        if(id!=k&&!id.StartsWith(k+"_"))continue;
                        if(Place(k,t.position,t.rotation,t.lossyScale,c=>c.Prop(k,t))){
                            foreach(Transform part in t){
                                if(k=="Prop_HellBrazier" && part.name!="Bowl" && part.name!="Stem" && part.name!="Base")continue;
                                Conceal(part.GetComponent<MeshRenderer>());
                            }
                        }
                        break;
                    }
                }
            }
            var scenery=GameObject.Find("Environment");
            if(scenery&&scenery.scene==gameObject.scene)FinishChapel(scenery.transform,shared);
            if(Application.isPlaying&&scenery&&scenery.scene==gameObject.scene){
                var boom=generated.AddComponent<AshFollow>();
                boom.Configure(Camera.main,GameObject.FindWithTag("Player")?.transform,
                    scenery.transform,generated.transform,attachedFigures);
            }
        }
    }
}
