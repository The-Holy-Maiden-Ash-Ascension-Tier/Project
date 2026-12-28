using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V = UnityEngine.Vector3;
using Q = UnityEngine.Quaternion;
using static UnityEngine.Mathf;

namespace ShengNv.Rendering
{
    public sealed partial class HellAshlightV3
    {
        sealed partial class Carver
        {
            // The dark leaves slide behind the original portal piers.
            public void Shutter(int s)
            {
                for(int j=0;j<10;j++){
                    float x=(j+.5f)*.166f;
                    float h=2.375f+1.516f*Sqrt(Max(0,1-(x+.065f)/1.665f));
                    V stem=X*s*x;
                    Box(stem+Y*h*.5f,new V(.155f,h,.064f),j%2==0?charred:slate,I,.017f);
                    if(j%2==0){
                        Rod(stem+back*.051f+Y*.05f,stem+back*.051f+Y*(h-.04f),.021f,.02f,brass);
                        for(int i=0;i<5;i++)
                            Orb(stem+back*.063f+Y*(.22f+.5f*i),V.one*.038f,bronze,I,7);
                    }
                }
                V p=Y*1.713f+back*.087f;
                for(int k=0;k<32;k++){
                    V At(int i,float r)=>p+new V(s*Sin(i*PI/32)*r,Cos(i*PI/32)*r,0);
                    Rod(At(k,1.219f),At(k+1,1.219f),.048f,.048f,brass,7);
                    Rod(At(k,.893f),At(k+1,.893f),.019f,.019f,bronze,6);
                    if(k%2==0){
                        V a=At(k,1.21f),b=At(k+1,.944f),c=At(k+2,1.21f);
                        Bar(a,b,.031f,.033f,bronze);Bar(b,c,.031f,.033f,bronze);
                        Orb(b+back*.023f,V.one*.039f,ruby,I,7);
                    }
                }
                for(int j=-1;j<=1;j+=2){
                    V At(float f)=>p+new V(s*(.19f+f*1.44f),j*(.084f+f*1.24f)-.146f*Sin(f*PI),-.119f-.085f*Sin(f*PI));
                    for(int i=0;i<16;i++){
                        V a=At(i/16f),b=At((i+1)/16f);
                        Hoop((a+b)*.5f,Q.FromToRotation(X,(b-a).normalized)*Q.Euler(90*(i%2)+26,0,0),.102f,.063f,.023f,i%4==0?bronze:iron,11);
                    }
                }
            }
            public void OathSeal()
            {
                Lathe(V.zero,front,slate,36,-.056f,.43f,.058f,.43f);
                Star(back*.081f,.56f,16,bronze,ruby);
                Hoop(back*.072f,front,.477f,.477f,.021f,emberGold,56);
                Hoop(back*.151f,front,.187f,.187f,.024f,brass,32);
                Orb(back*.155f,new V(.112f,.135f,.073f),ruby,I,16);
            }

            // Curving vellum, stitched spine, corner caps and uneven lines of dark ink.
            void Book(V p,float size)
            {
                Box(p,new V(.079f,.092f,.476f)*size,charred,I,.016f);
                Color32 parchment=new Color32(214,182,124,111),ink=new Color32(45,28,21,115);
                for(int s=-1;s<=1;s+=2){
                    V Page(float t,float v,int layer){
                        float y=.049f+.052f*Sin(PI*Pow(t,.74f))+.004f*Sin(v*7+t*4)+.0031f*layer;
                        return p+new V(s*(.008f+.306f*t),y,v*.203f)*size;
                    }
                    Box(p+X*s*(.17f*size),new V(.336f,.039f,.458f)*size,cloth,I,.009f);
                    for(int i=0;i<14;i++){
                        float a=i/14f,b=(i+1)/14f;
                        V bl=Page(a,-s,0),br=Page(b,-s,0),tl=Page(a,s,0),tr=Page(b,s,0);
                        Poly(bl,tl,tr,parchment,br);
                        foreach(int j in new[]{-1,1}){
                            V l=Page(a,j,0),r=Page(b,j,0);
                            Poly(l,r,new V(r.x,p.y+.02f,r.z),parchment,new V(l.x,p.y+.02f,l.z));
                            Poly(r,l,new V(l.x,p.y+.02f,l.z),parchment,new V(r.x,p.y+.02f,r.z));
                        }
                    }
                    void Stroke(float a,float b,float z,float w,Color32 col){
                        V u=Page(a,z,1),v=Page(b,z,1);
                        Poly(u,u+Z*w,v+Z*w,col,v);Poly(v,v+Z*w,u+Z*w,col,u);
                    }
                    var edgeA=Page(1,1,0);var edgeB=Page(1,-1,0);
                    V lowA=new V(edgeA.x,p.y+.019f,edgeA.z),lowB=new V(edgeB.x,p.y+.019f,edgeB.z);
                    Poly(edgeA,lowA,lowB,parchment,edgeB);Poly(edgeB,lowB,lowA,parchment,edgeA);
                    for(int i=0;i<15;i++){
                        float end=(i==14||i==7)?.61f:R(.81f,.94f);
                        float a=i<3?.323f:.12f;
                        float z=.794f-i*.108f;
                        while(a<end-.031f){
                            float b=Min(end,a+R(.009f,.044f));float height=R(.003f,.008f)*size;
                            Stroke(a,b,z,height,i==0||i==8?cloth:ink);
                            if(R(0,1)<.47f)Stroke(a,a+.006f,z-.013f,height+.007f,ink);
                            a=b+R(.003f,.014f)+(R(0,1)>.75f?.043f:0);
                        }
                    }
                    for(int i=0;i<6;i++)Stroke(.105f+i*.03f,.135f+i*.03f,.53f,.065f*size,cloth);
                    V jewel=Page(.193f,.675f,1)+Y*.006f;
                    Hoop(jewel,Q.Euler(0,0,s*12),.018f*size,.018f*size,.003f*size,bronze,14);
                    Orb(jewel,new V(.008f,.003f,.008f)*size,emberGold);
                    for(int i=0;i<18;i++)Stroke(i*.05f+.052f,i*.05f+.102f,-.864f,.003f*size,brass);
                    for(int j=-1;j<=1;j+=2)Box(p+new V(s*.312f,.008f,j*.208f)*size,new V(.052f,.042f,.05f)*size,brass,I,.008f);
                }
                Bar(p+Y*.058f,p+Y*.048f-Z*.29f*size,.025f,.012f,cloth);
            }
            public void Mensa()
            {
                // All surfaces sit over the original stone altar footprint.
                Box(Y*.073f,new V(5.04f,.146f,2.63f),slate,I,.039f);
                Box(Y*.193f,new V(4.897f,.094f,2.46f),stone,I,.025f);
                Box(Y*.344f,new V(3.488f,.21f,1.388f),basalt,I,.04f);
                Box(Y*.713f,new V(3.23f,.652f,1.195f),ash,I,.047f);
                Box(Y*.974f,new V(3.51f,.075f,1.37f),bronze,I,.015f);
                Box(Y*1.042f,new V(3.63f,.113f,1.428f),chalk,I,.026f);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<3;j++){
                        V foot=new V(s*(.68f+j*.388f),.413f,-.613f);
                        Arch(foot,.145f,.307f,.163f,.052f,.094f,stone,true);
                        Star(foot+Y*.261f+back*.063f,.119f,8,brass,j==1?blue:ruby);
                    }
                    for(int i=-1;i<=1;i+=2){
                        V a=new V(s*1.627f,.436f,.574f*i);
                        Lathe(a,I,stone,10,0,.142f,.063f,.133f,.112f,.086f,.399f,.082f,.452f,.124f,.505f,.125f);
                        Hoop(a+Y*.128f,I,.095f,.095f,.014f,brass,14);
                    }
                    V end=X*1.32f*s+Y*1.1f-Z*.08f;
                    Lathe(end,I,bronze,16,0,.21f,.065f,.216f,.093f,.154f,.146f,.134f,.176f,.064f,.29f,.057f,.344f,.109f,.39f,.104f,.43f,.055f,.794f,.054f,.87f,.137f,.925f,.119f);
                    for(int j=-1;j<=1;j+=2){
                        V Point(float f)=>end+new V(j*.28f*Sin(f*PI*.5f),.58f+.355f*f*f,0);
                        for(int k=0;k<8;k++)Rod(Point(k/8f),Point((k+1)/8f),.029f,.029f,bronze);
                        Orb(Point(.86f),new V(.059f,.08f,.059f),brass);
                    }
                    for(int j=-1;j<=1;j++)Candle(end+new V(.28f*j,.925f,0),j==0?.634f:.41f);
                    for(int j=0;j<5;j++)Candle(X*s*(1.68f+.36f*(j%2))+Z*(-.926f+.364f*(j/2)) + Y*.245f,R(.24f,.55f));
                }
                // A pall folded over the lip and hemmed with pinned gold braid.
                V Pt(int i,int j){
                    float t=i/32f-.5f,v=j/27f;
                    return X*t*1.023f+Y*(1.119f-.78f*v+.06f*v*Abs(t))+back*(.739f+(.016f+.058f*v)*Sin(t*32+v*.54f)+.024f*v);
                }
                Box(Y*1.112f,new V(1.02f,.026f,1.486f),cloth,I,.005f);
                for(int i=0;i<32;i++){
                    for(int j=0;j<27;j++){
                        var c=i==1||i==30||j==25?bronze:cloth;
                        Poly(Pt(i,j),Pt(i+1,j),Pt(i+1,j+1),c,Pt(i,j+1));
                    }
                    Rod(Pt(i,27),Pt(i,27)-Y*R(.047f,.092f),.009f,.007f,brass,5);
                }
                Star(back*.829f+Y*.741f,.29f,12,bronze,amberGlass);
                Book(Y*1.152f+back*.18f,1.44f);
                V cup=X*.709f+Y*1.12f+Z*.13f;
                Lathe(cup,I,bronze,20,0,.118f,.026f,.12f,.064f,.063f,.1f,.025f,.16f,.027f,.18f,.051f,.205f,.042f,.237f,.035f,.255f,.079f,.314f,.122f,.439f,.151f);
                Hoop(cup+Y*.443f,I,.145f,.145f,.011f,brass,32);
                Lathe(cup,I,cloth,18,.44f,.13f,.443f,.134f);
                for(int n=0;n<9;n++)Orb(cup+Y*.383f+Rad(n*PI*2/9)*.137f,V.one*.02f,ruby,I,7);
            }
            // Pipe case beneath the high windows. Three graduated ranks over a carved gallery.
            // Socket plates anchor the catenary to opposite buildings.
            public void VigilSpan()
            {
                V Strand(float u)=>new V(9.68f*u,.962f*(Cosh(u*3.22f)-1),.093f*Sin(2*PI*u));
                float Cosh(float t)=>(Exp(t)+Exp(-t))*.5f;
                for(int j=0;j<56;j++){
                    V a=Strand(j/56f-.5f),b=Strand((j+1)/56f-.5f);
                    Hoop((a+b)*.5f,Q.FromToRotation(X,(b-a).normalized)*Q.Euler(j%2*81f,0,0),V.Distance(a,b)*.72f,.079f,.022f,iron,9);
                }
                for(int s=-1;s<=1;s+=2){
                    V socket=Strand(s*.5f);
                    Box(socket-X*s*.172f,new V(.62f,.422f,.419f),basalt,I,.058f);
                    Box(socket-X*s*.47f,new V(.034f,.461f,.461f),brass,I,.012f);
                    Rod(socket-X*s*.105f-Y*.843f,socket-X*s*.562f,.048f,.061f,iron);
                    for(int k=0;k<3;k++){
                        V bud=Strand(s*(.19f+.106f*k));
                        float drop=k==1?.69f:.35f;
                        Rod(bud,bud-Y*drop,.013f,.018f,brass);
                        var p=bud-Y*drop;
                        Hoop(p,front,.123f,.123f,.018f,brass,16);
                        Box(p,new V(.116f,.116f,.054f),amberGlass,Q.Euler(0,0,45),.013f);
                        Lathe(p,I,bronze,6,-.33f,.006f,-.163f,.048f,-.078f,.025f);
                    }
                }
                V hub=-Y*.78f;
                Rod(V.zero,hub,.039f,.028f,brass);
                for(int i=0;i<8;i++){
                    var a=Rad(i*.25f*PI);
                    Rod(hub+a*.293f+Y*.194f,hub+a*.243f-Y*.228f,.022f,.021f,iron,6);
                    Rod(hub+a*.317f+Y*.213f,hub+Y*.505f,.022f,.029f,brass,6);
                    Rod(hub+a*.231f-Y*.245f,hub-Y*.47f,.021f,.031f,brass,6);
                }
                Lathe(hub,I,iron,8,-.52f,.014f,-.257f,.28f,-.218f,.281f,.192f,.317f,.24f,.349f,.507f,.087f);
                Lathe(hub,I,Tint(amberGlass,1.21f),8,-.208f,.283f,.18f,.316f);
                Hoop(hub+Y*.026f,I,.319f,.319f,.021f,bronze,8);
                Orb(hub-Y*.52f,V.one*.06f,ruby,I,10);
            }
            public void Organ()
            {
                Box(Y*2.85f,new V(6.6f,5.7f,.7f),charred,I,.042f);
                for(int tier=0;tier<3;tier++){
                    float y=2.19f+.13f*tier;
                    Box(Y*y+back*.325f,new V(6.83f+tier*.073f,.126f,.61f+.194f*tier),tier==1?brass:oak,I,.021f);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<4;i++){
                        V seat=X*s*(.409f+.813f*i)+back*.425f;
                        Arch(seat+Y*.194f,.301f,1.22f,.528f,.089f,.164f,oak,true);
                        Arch(seat+Y*.23f+back*.048f,.252f,1.14f,.476f,.035f,.138f,brass);
                        Star(seat+Y*1.387f+back*.063f,.178f,8,brass,ruby);
                        for(int j=-1;j<=1;j++){
                            V slat=seat+X*.114f*j+Y*.291f;
                            Box(slat+Y*.388f,new V(.078f,.8f,.132f),oak,I,.014f);
                        }
                    }
                    foreach(float x in new[]{.936f,2.218f,3.257f}){
                        V a=Y*2.47f+X*s*x+back*.44f;
                        float h=x<1?3.79f:x>3?3.6f:2.33f;
                        Lathe(a,I,oak,12,0,.199f,.177f,.198f,.248f,.133f,h-.35f,.131f,h-.16f,.201f,h,.211f);
                        Finial(a+Y*h,.24f);
                        for(int j=0;j<4;j++)Hoop(a+Y*(.3f+j*(h-.692f)/3),I,.145f,.145f,.012f,bronze,16);
                    }
                }
                for(int j=-20;j<=20;j++){
                    float x=j*.153f;
                    if(Abs(x)<.79f||Abs(Abs(x)-.936f)<.174f||Abs(Abs(x)-2.218f)<.158f)continue;
                    float h=Abs(x)<.94f?3.44f-1.6f*Abs(x):1.44f+1.79f*Pow(Abs(Abs(x)-1.77f)*.73f,1.63f);
                    V a=new V(x,2.5f,-.572f-.13f*Cos(x*3.4f));
                    Color32 c=j%3==0?chalk:bronze;
                    Lathe(a,I,c,12,0,.025f,.24f,.069f,.31f,.07f,.36f,.063f,h-.072f,.067f,h-.048f,.076f,h,.073f);
                    Box(a+Y*.337f+back*.064f,new V(.081f,.067f,.018f),voidTint);
                    Box(a+Y*.384f+back*.071f,new V(.087f,.018f,.02f),brass);
                }
                for(int j=-2;j<=2;j++){
                    V p=X*j*1.27f+Y*2.235f+back*.876f;
                    Star(p,.175f,10,bronze,amberGlass);
                }
                // The two halves of the console follow the masonry support in the middle.
                for(int s=-1;s<=1;s+=2){
                    V origin=X*s*1.905f+back*.798f;
                    for(int k=0;k<2;k++){
                        V shelf=origin+Y*(1.02f+.165f*k)+Z*.122f*k;
                        Box(shelf,new V(1.742f,.078f,.511f),charred,I,.018f);
                        Box(shelf+back*.26f,new V(1.698f,.014f,.034f),brass);
                        for(int j=0;j<28;j++){
                            var key=shelf+X*((j-13.5f)*.054f);
                            Box(key+Y*.066f,new V(.051f,.048f,.385f),new Color32(209,186,148,111),I,.005f);
                            if(j%7!=2&&j%7!=6)Box(key+Y*.106f+Z*.047f+X*.027f,new V(.033f,.043f,.237f),charred,I,.004f);
                        }
                    }
                    for(int j=0;j<8;j++){
                        var a=origin+Y*1.445f+Z*.22f+X*((j-3.5f)*.168f);
                        Rod(a,a+back*.087f,.018f,.019f,iron);
                        Orb(a+back*.091f,V.one*.043f,bronze,I,8);
                    }
                    for(int k=-1;k<=1;k+=2){
                        V a=origin+X*k*.834f+Z*.329f;
                        Beam(a+Y*.481f,a+Y*.956f+back*.444f,.109f,.122f,oak);
                        Box(a+Y*1.195f+back*.17f,new V(.105f,.496f,.63f),oak,I,.022f);
                        Candle(a+Y*1.442f+back*.222f,.351f);
                    }
                    for(int k=0;k<16;k++){
                        V Crown(int i)=>new V(s*(.913f+i*.145f),4.724f+.89f*Pow(Abs(i-8)*.125f,1.64f),-.741f);
                        V l=Crown(k),r=Crown(k+1);
                        Rod(l,r,.045f,.046f,brass);
                        if(k%2==0){
                            Rod(l,l+Y*.224f,.051f,.003f,bronze);
                            Orb(l+back*.063f,V.one*.036f,ruby);
                        }
                    }
                }
                Star(Y*3.12f+back*1.084f,.43f,12,brass,ruby);
                Box(Y*.11f+back*.38f,new V(6.95f,.221f,1.32f),slate,I,.038f);
                Box(Y*.227f+back*.42f,new V(6.76f,.096f,1.09f),chalk,I,.021f);
            }

            public void Archive()
            {
                Box(Y*1.497f,new V(2.42f,2.98f,.244f),charred,I,.027f);
                for(int j=0;j<=5;j++){
                    float y=.105f+j*.542f;
                    Box(Y*y+back*.145f,new V(2.538f,.085f,.55f),oak,I,.018f);
                    if(j==5)break;
                    float l=-1.108f;
                    while(l<.988f){
                        float w=R(.051f,.142f),h=R(.27f,.45f);
                        V root=X*(l+.5f*w)+Y*(y+.047f)+back*R(.259f,.301f);
                        var c=R(0,1)<.27f?silk:R(0,1)<.31f?slate:oak;
                        Box(root+Y*h*.5f,new V(w,h,.235f),Tint(c,R(.53f,.93f)),I,.009f);
                        Box(root+Y*h*.74f+back*.124f,new V(w*.912f,.016f,.012f),brass);
                        if(w>.098f)Box(root+Y*h*.19f+back*.124f,new V(w*.858f,.011f,.012f),brass);
                        l+=w+.009f;
                    }
                }
                foreach(int s in new[]{-1,1}){
                    Lathe(X*s*1.187f+back*.391f,I,oak,9,0,.112f,.221f,.113f,.282f,.075f,2.71f,.074f,2.8f,.106f,2.97f,.106f);
                    Finial(X*s*1.187f+back*.39f+Y*2.97f,.49f);
                }
                Box(Y*2.96f+back*.096f,new V(2.675f,.113f,.74f),oak,I,.017f);
                Box(Y*2.872f+back*.136f,new V(2.56f,.039f,.625f),brass);
            }
            public void Notes()
            {
                Book(new V(-21.61f,1.437f,156.847f),1.01f);
                V q=new V(-21.06f,1.413f,156.71f);
                Lathe(q,I,inkBlue,14,0,.116f,.042f,.117f,.14f,.108f,.165f,.04f,.187f,.039f);
                Hoop(q+Y*.18f,I,.043f,.043f,.009f,brass,12);
                V end=q+new V(.222f,.606f,.091f);
                Rod(q+Y*.143f,end,.009f,.004f,pale,6);
                Plume(V.Lerp(q,end,.561f),end+X*.032f-Y*.116f,end,.055f,chalk,false);

            }
            static readonly Color32 inkBlue=new Color32(38,59,68,193);

            // The liquid is a convex, tapering ribbon with separately modelled branching drips.
            void Runoff(float height,float width)
            {
                for(int track=-2;track<=2;track++){
                    int n=Max(14,CeilToInt(height*6));
                    int steps=track==0?10:5;
                    float end=track==0?0:height*R(.0f,.45f);
                    float r=track==0?width*.29f:R(.044f,.078f);
                    V Point(int i,int j){
                        float t=i/(float)n,u=j*2f/steps-1;
                        float reach=Lerp(end,height-.30f,t),phase=reach*1.29f+track*2.14f;
                        float x=Sin(reach*.89f)*.064f+Cos(phase*2.8f)*.039f+track*.188f*width;
                        float spread=.67f+.23f*Sin(phase)+.17f*Cos(phase*2.2f)+.21f*t;
                        float rad=r*spread;
                        if(track!=0)rad*=Clamp01(t*14);
                        float relief=.043f+.12f*t*t+.153f*Pow(t,8);
                        float ridge=rad*(1.12f-u*u)*.58f;
                        return new V(x+rad*u,reach,-relief-ridge-.025f*track);
                    }
                    for(int i=0;i<n;i++)for(int j=0;j<steps;j++){
                        float weight=Sin((j+.5f)*PI/steps);
                        var c=new Color32((byte)(135+110*weight),61,13,105);
                        var a=Point(i,j);var b=Point(i+1,j);var d=Point(i,j+1);var e=Point(i+1,j+1);
                        Poly(a,b,e,c,d);
                        Poly(a,d,e,c,b);
                    }
                }
            }

            // Fire drains. A casting lip and cooled sinter follow the source of each stream.
            public void Spout(float h,float w)
            {
                float width=Min(1.34f,.51f*w);
                Runoff(h,width);
                Box(Y*(h-.11f),new V(width+.492f,.27f,.471f),basalt,I,.043f);
                Box(Y*(h-.26f)+back*.07f,new V(width+.267f,.122f,.536f),brass,I,.021f);
                Box(Y*(h-.426f)+back*.097f,new V(width,.364f,.407f),voidTint,I,.025f);
                for(int s=-1;s<=1;s+=2){
                    V cheek=X*s*width*.563f+Y*(h-.396f)+back*.21f;
                    Lathe(cheek,I,stone,8,-.4f,.104f,-.192f,.157f,.214f,.122f);
                    Star(cheek+back*.117f,.134f,8,bronze,ruby);
                    for(int j=0;j<19;j++){
                        float f=(j+.5f)/19f;
                        V u=X*s*(.44f+.09f*Sin(7*f+s*1.1f)+.095f*Sin(23*f)+.145f*(1-f))+Y*h*f;
                        Chip(u+back*.021f,new V(R(.14f,.326f),Min(.54f,h*R(.039f,.087f)),R(.137f,.318f)),Tint(ash,R(.64f,1.28f)),Q.Euler(R(-17f,17f),j*39,11*s));
                    }
                }
                for(int i=0;i<30;i++){
                    V p=Rad(i*.792f)*R(.24f,.931f);p.z=-Abs(p.z);
                    Chip(p+Y*.08f,new V(R(.12f,.58f),R(.15f,.42f),R(.103f,.421f)),i%5==1?ember:basalt,Turn(17*i));
                }
            }
        }
        // Per-zone batches. One quad per coal, glint or footing, with no Update loop.
        sealed class Imprints
        {
            readonly List<V> points=new List<V>();
            readonly List<Vector2> coords=new List<Vector2>();
            readonly List<Vector4> info=new List<Vector4>();
            readonly List<Color> colors=new List<Color>();
            readonly List<int> faces=new List<int>();
            readonly System.Random gen=new System.Random(550042);
            float Next()=> (float)gen.NextDouble();
            void Quad(V p,V x,V y,Color c,Vector4 data)
            {
                int n=points.Count;
                for(int k=0;k<4;k++){
                    float a=k==1||k==2?1:-1,b=k>=2?1:-1;
                    points.Add(p+x*a+y*b);coords.Add(new Vector2(a,b));colors.Add(c);info.Add(data);
                }
                faces.Add(n);faces.Add(n+1);faces.Add(n+2);faces.Add(n);faces.Add(n+2);faces.Add(n+3);
            }
            public void Shade(V pos,float width,float depth,float opacity,Q basis=default)
            {
                if(basis==default)basis=Q.identity;
                Quad(pos+V.up*.013f,basis*V.right*width,basis*V.forward*depth,new Color(0,0,0,opacity),Vector4.zero);
            }
            public void Glow(V p,float size,float weight){
                Quad(p,V.zero,V.zero,new Color(1,.352f,.073f,weight),new Vector4(size,size,Next()*127,0));
            }
            public void Coal(V p,float size=1)
            {
                Glow(p+V.up*.3f*size,size*1.24f,.27f);
                for(int i=0;i<9;i++){
                    float r=Next()*.423f*size,a=Next()*PI*2;
                    V tip=p+new V(r*Cos(a),-r*.19f,r*Sin(a));
                    Quad(tip,V.zero,V.zero,new Color(1,1,1,.85f),
                        new Vector4((.133f+Next()*.206f)*size,(.60f+Next()*.73f)*size,Next()*72,1));
                }
                for(int i=0;i<12;i++)
                    Mote(p+new V(Next()-.5f,0,Next()-.5f)*size*.54f,.015f+Next()*.014f,true);
            }
            public void Mote(V p,float size,bool ember)
            {
                var c=ember?new Color(1,.345f,.035f,.84f):new Color(.97f,.721f,.355f,.42f);
                Quad(p,V.zero,V.zero,c,new Vector4(size,size*(ember?1.84f:1.04f),Next()*157,2));
            }
            public Mesh Finish(string title,bool expand){
                var mesh=new Mesh{name=title};
                mesh.SetVertices(points);mesh.SetColors(colors);
                mesh.SetUVs(0,coords);mesh.SetUVs(1,info);mesh.SetTriangles(faces,0);
                if(expand){var b=mesh.bounds;b.Expand(new V(6,10,6));mesh.bounds=b;}
                return mesh;
            }
        }

        // Floor normals match the level's six sloping street sections.
        static Q PitchAt(V p)
        {
            if(p.z>60&&p.z<80&&p.x>28)return Q.Euler(6.277f,0,0);
            if(p.z>88&&p.z<98&&Abs(p.x)>12&&Abs(p.x)<28)return Q.Euler(0,0,-Sign(p.x)*7.125f);
            if(p.z>98&&p.z<114&&p.x< -28)return Q.Euler(-6.419f,0,0);
            if(p.z>119&&p.z<129&&p.x> -28&&p.x< -8)return Q.Euler(0,0,-7.407f);
            if(p.z>36&&p.z<46&&p.x>6&&p.x<24)return Q.Euler(0,0,9.462f);
            return Q.identity;
        }
        // Only solid architectural volumes. Keep the centre aisle, items and trigger approach clear.
        const float KeeperOffset=1.156f;
        internal static float ShaftZ(int side,int bay) => 148.1f+9.32f*bay+(side<0&&bay==2?KeeperOffset:0);
        void ProtectStonework(){
            var root=Part("Cathedral | stonework",generated.transform).transform;
            void Solid(string title,V p,V dims){
                var g=Part(title,root);
                g.transform.position=p;
                g.AddComponent<BoxCollider>().size=dims;
            }
            void Column(float x,float z,float r,float h,float y=0){
                var g=Part("Stone shaft",root);
                g.transform.position=new V(x,y+h*.5f,z);
                var post=g.AddComponent<CapsuleCollider>();
                post.radius=r;post.height=h;
            }
            foreach(int s in new[]{-1,1}){
                foreach(float z in new[]{152,162,172,182})Column(s*16.2f,z,1.016f,15.92f);
                for(int j=0;j<5;j++)Column(s*17.03f,ShaftZ(s,j),.718f,8.52f);
                foreach(float z in new[]{140.86f,143.04f,145.22f})Column(7.48f*s,z,.566f,5.4f);
                foreach(float z in new[]{157,177})Column(s*15.5f,z,.613f,1.64f);
                foreach(float z in new[]{155,166})Column(-17.51f,z+1.32f*s,.203f,3.8f);
                Column(2.42f*s,138.9f,.502f,4.2f);
                Column(2.23f*s,185.05f,.455f,4.5f);
                Column(6.51f*s,146.48f,.735f,15.9f);
                Column(4.58f*s,29,.615f,6.45f);
                Column(33+4.58f*s,80,.621f,6.48f,.8f);
                Column(-33+4.58f*s,98,.62f,6.48f,.8f);
                Column(20,93+4.58f*s,.62f,6.48f,1.8f);
                Solid("Votive recess",new V(s*9.03f,1.214f,185.606f),new V(12.32f,2.428f,.921f));
            }
            // Keep the pivot outside the window reveals and carved door surrounds.
            foreach(Transform t in generated.transform){
                if(!t.name.StartsWith("Facade "))continue;
                var front=Part("Facade returns",root);
                front.transform.SetPositionAndRotation(t.TransformPoint(new V(0,1.27f,-.062f)),t.rotation);
                front.transform.localScale=t.lossyScale;
                front.AddComponent<BoxCollider>().size=new V(9.92f,4.96f,.63f);
            }
            Solid("Cot edge",new V(-21.592f,.365f,167.5f),new V(.252f,.59f,2.128f));
            Solid("Organ case",new V(16.994f,2.77f,166.78f),new V(1.126f,5.54f,6.782f));
            Solid("Trial stacks",new V(-21,1.93f,150.929f),new V(2.58f,3.06f,.593f));
            Solid("Keeper stacks",new V(-20.9f,1.52f,160.958f),new V(2.58f,3.04f,.59f));
            Solid("Keeper stacks",new V(-20.01f,1.52f,169.649f),new V(2.58f,3.04f,.59f));
            // PortalTrigger starts at z=184.6. Its overrun is enough for the character capsule
            // to enter the trigger before the closed door or the far side of the veil.
            Solid("Threshold backstop",new V(0,2.13f,185.007f),new V(5.96f,4.26f,.36f));
        }

        void FinishChapel(Transform env,Material relief)
        {
            var glowShader=Resources.Load<Shader>("VigilLight");
            var shadeShader=Resources.Load<Shader>("Footing");
            if(!glowShader||!shadeShader)return;
            Material light=NewMat(glowShader,"Vigil | gold dust");
            light.SetTexture("_Quarry",darkStone.GetTexture("_Quarry"));
            Material shade=NewMat(shadeShader,"Vigil | contact shade");
            var ground=new Imprints();var outside=new Imprints();var inside=new Imprints();
            var interior=env.Find("OldChurch_Complete");
            var library=new Dictionary<string,Mesh>();
            int channel=0;
            GameObject Mount(string key,V at,float yaw,System.Action<Carver> carve,bool shadows=true)
            {
                if(!library.TryGetValue(key,out var mesh)){
                    var c=new Carver(36453+library.Count);
                    carve(c);mesh=Keep(c.Finish(key));mesh.UploadMeshData(true);library.Add(key,mesh);
                }
                var g=Part(key,generated.transform);
                g.transform.SetPositionAndRotation(at,Q.Euler(0,yaw,0));
                RenderMesh(g,mesh,relief,shadows);return g;
            }
            void Sheet(string title,Imprints data,Material material,Transform parent){
                var mesh=Keep(data.Finish(title,material==light));mesh.UploadMeshData(true);
                RenderMesh(Part(title,parent),mesh,material,false);
            }
            if(interior){
                if(Application.isPlaying)ProtectStonework();
                foreach(Transform t in interior){
                    if(t.name=="Altar"||t.name=="Altar_Platform")Conceal(t.GetComponent<MeshRenderer>());
                }
                Mount("Altar of the Vigil",new V(-7,0,183),0,c=>c.Mensa());
                Mount("East organ",new V(17.267f,0,166.78f),90,c=>c.Organ());
                Mount("Inkwell and folio",V.zero,0,c=>c.Notes());
                Mount("Archive",new V(-21,.409f,150.78f),180,c=>c.Archive());
                Mount("Archive",new V(-20.9f,0,160.8f),180,c=>c.Archive());
                Mount("Archive",new V(-20.01f,0,169.81f),0,c=>c.Archive());
                ground.Shade(new V(-7,.247f,183),2.52f,1.32f,.78f);
                ground.Shade(new V(-7,0,183),3.49f,1.99f,.71f);
                ground.Shade(new V(16.85f,0,166.78f),1.31f,4.96f,.71f);
                ground.Shade(new V(-20.5f,0,166),1.55f,.872f,.57f);
                ground.Shade(new V(-22.04f,0,167.5f),1.29f,1.94f,.54f);
                ground.Shade(new V(-21.61f,.403f,157),2.04f,1.26f,.64f);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<4;j++)ground.Shade(new V(s*16.2f,0,152+10*j),2.35f,2.4f,.78f);
                    for(int j=0;j<5;j++)ground.Shade(new V(s*17.03f,0,ShaftZ(s,j)),1.8f,1.73f,.71f);
                    for(int j=0;j<7;j++){
                        V candle=new V(s*(3.74f+j*1.72f),1.24f,184.964f);
                        inside.Glow(candle,1.03f,.245f);
                        for(int k=-2;k<=2;k++)inside.Glow(candle+V.right*k*.196f,.179f,.28f);
                    }
                    foreach(float z in new[]{157f,177f}){
                        var basePt=new V(15.5f*s,0,z);
                        inside.Coal(basePt+V.up*1.575f);ground.Shade(basePt,1.17f,1.17f,.71f);
                    }
                    inside.Glow(new V(16.57f,1.91f,166.78f-1.905f*s),.756f,.148f);
                    inside.Glow(new V(-7+1.32f*s,2.62f,182.73f),.81f,.25f);
                }
                inside.Glow(new V(-19.96f,1.325f,166.17f),.57f,.36f);
                var dust=new System.Random(544);
                float Val(float l,float h)=>Lerp(l,h,(float)dust.NextDouble());
                for(int k=0;k<4;k++)for(int j=0;j<131;j++){
                    float reach=Val(.91f,19f);
                    inside.Mote(new V(17.34f-reach,Val(5.41f,10.43f)-reach*.48f,153+10*k-.24f*reach+Val(-1.26f,1.26f)),Val(.0075f,.024f),false);
                }
            }

            void Suspend(V p,float yaw){
                Mount("Vigil lanterns",p,yaw,c=>c.VigilSpan(),false);
                outside.Glow(p-V.up*.749f,1.09f,.39f);
            }
            Suspend(new V(12,6.83f,41),90);
            Suspend(new V(-17.72f,7.44f,93),90);
            Suspend(new V(-33,7.71f,104.13f),0);
            Suspend(new V(-22,7.16f,124),90);

            // Existing flames, torches and lava sources keep their positions and lights.
            foreach(var t in env.GetComponentsInChildren<Transform>(false)){
                if(t.name=="Prop_HellBrazier"){
                    var p=t.position;
                    (p.z>145?inside:outside).Coal(p+V.up*1.58f,.91f);
                    ground.Shade(p,1.16f,1.16f,.66f);
                }else if(t.name=="Prop_HellTorch"){
                    var tip=t.Find("Embers");if(tip)outside.Coal(tip.position,.49f);
                }else if(t.name=="Prop_LavaFall"){
                    var stream=t.Find("Flow");var pool=t.Find("Splash");
                    if(!stream||!pool)continue;
                    var r=stream.GetComponent<MeshRenderer>();var hot=t.Find("Flow_Core");
                    var b=r.bounds;
                    V flow=pool.position-b.center;flow.y=0;
                    var q=Q.LookRotation(-flow.normalized);
                    float height=b.size.y,width=Max(b.size.x,b.size.z);
                    V foot=b.center-V.up*(height*.5f);
                    Mount("Channel "+channel++,foot,q.eulerAngles.y,c=>c.Spout(height,width),false);
                    Conceal(r);
                    if(hot)Conceal(hot.GetComponent<MeshRenderer>());
                    var air=foot.z>145?inside:outside;
                    for(int i=0;i<6;i++)air.Glow(foot+flow*.71f+V.up*(.26f+(height-.63f)*i/5f),Min(1.65f,.73f*width),.187f);
                }
            }
            foreach(Transform t in generated.transform){
                string id=t.name;
                if(id=="Prop_BarrelGroup"||id=="Prop_CrateStack"||id=="Prop_BrokenCart"||id=="Lances"||id=="Standard"){
                    var r=t.GetComponentInChildren<MeshRenderer>();
                    if(!r)continue;
                    var b=r.bounds;V centre=t.position;centre.x=b.center.x;centre.z=b.center.z;
                    ground.Shade(centre,Max(.41f,b.extents.x*1.53f),Max(.42f,b.extents.z*1.46f),.68f,PitchAt(centre));
                }
            }
            ground.Shade(V.zero,2.51f,2.51f,.72f);
            for(int i=0;i<6;i++){
                V fire=Q.Euler(0,60*i,0)*V.forward*.872f+V.up*.618f;
                outside.Coal(fire,1.21f+.36f*Sin(i*13.7f));
            }
            ground.Shade(new V(45.5f,3,56),1.86f,1.83f,.73f);
            for(int s=-1;s<=1;s+=2){
                V basePt=new V(-17.65f,0,4+s*3.55f);
                outside.Coal(basePt+V.up*1.558f,.92f);
                ground.Shade(basePt,1.04f,1.04f,.78f);
            }
            // Each mobile imprint is owned by its visual. It follows movement and deactivation.
            foreach(var g in attachedFigures){
                if(!g||!(g.name=="Ash hound"||g.name.StartsWith("Vestment ")))continue;
                var t=g.transform;
                bool hound=g.name=="Ash hound",heavy=g.name!="Vestment 0"&&!hound;
                var marks=new Imprints();
                var q=Q.Inverse(t.rotation)*PitchAt(t.position)*t.rotation;
                marks.Shade(V.zero,hound?.625f:heavy?.934f:.731f,hound?1.36f:heavy?.742f:.513f,.57f,q);
                marks.Shade(V.zero,hound?.306f:heavy?.59f:.38f,hound?1.047f:heavy?.551f:.4f,.56f,q);
                if(!hound&&!heavy)foreach(int s in new[]{-1,1})marks.Shade(q*new V(s*.222f,0,.144f*s-.063f),.19f,.32f,.67f,q);
                Sheet("Feet",marks,shade,t);
            }
            Sheet("Ground contact",ground,shade,generated.transform);
            Sheet("Sanctuary embers",inside,light,generated.transform);
            Sheet("Street embers",outside,light,generated.transform);
        }
    }
}