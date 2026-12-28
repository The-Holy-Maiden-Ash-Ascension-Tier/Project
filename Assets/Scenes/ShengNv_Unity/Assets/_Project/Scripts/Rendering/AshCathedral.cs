using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

namespace ShengNv.Rendering
{
 public sealed partial class HellAshlightV3
 {
    readonly List<GameObject> attachedFigures=new List<GameObject>();
    sealed partial class Carver
    {
        static readonly V X=V.right,Z=V.forward;
        static readonly Q front=Q.Euler(90,0,0);
        static readonly Color32
            bronze=new Color32(209,152,79,202), silk=new Color32(151,42,30,54),
            pale=new Color32(179,170,152,0), blue=new Color32(99,165,196,135),
            emberGold=new Color32(255,172,78,135), grey=new Color32(87,79,85,0);
        // Rolled edges, almond-shaped vanes and changes of diameter along a swept profile.
        void Rod(V a,V b,float r,float end,Color32 col,int n=8){
            var v=b-a;if(v.sqrMagnitude<.000001f)return;
            Lathe(a,Q.FromToRotation(Y,v.normalized),col,n,0,r,v.magnitude,end);
        }
        void Orb(V p,V dims,Color32 col,Q q=default,int n=10){
            if(q==default)q=I;
            V[] prev=null;
            // Build actual triangle fans at the poles. A zero-width final ring
            // would make the first three vertices of a quad collinear.
            for(int j=1;j<6;j++){
                float a=PI*(j/6f-.5f);var next=new V[n];
                for(int k=0;k<n;k++)next[k]=p+q*V.Scale(dims,Rad(2*PI*k/n)*Cos(a)+Y*Sin(a));
                if(prev!=null)Join(prev,next,col);
                else Lid(next,p-q*Y*dims.y,col,false);
                prev=next;
            }
            Lid(prev,p+q*Y*dims.y,col,true);
        }
        void Star(V p,float r,int n,Color32 metal,Color32 gem){
            Hoop(p,front,r*.88f,r*.88f,r*.032f,metal,32);
            for(int k=0;k<n;k++){
                V a=XY(k*PI*2/n),b=XY((k+.25f)*PI*2/n);
                V l=p+a*r*.12f,m=p+b*r*.46f,h=p+a*r*(k%2==0?1:.73f);
                V peak=p+a*r*.42f+back*r*.126f;
                V rev=p+XY((k-.25f)*PI*2/n)*r*.46f;
                Poly(l,m,peak,metal);Poly(peak,m,h,metal);
                Poly(l,peak,rev,Tint(metal,.66f));Poly(peak,h,rev,Tint(metal,.74f));
            }
            Orb(p+back*r*.09f,V.one*r*.142f,gem,I,12);
        }
        void Plume(V start,V mid,V tip,float width,Color32 col,bool ridge){
            V a0=V.zero,b0=V.zero,c0=V.zero;
            V normal=V.Cross(tip-start,back).normalized;
            for(int j=0;j<=7;j++){
                float t=j/7f;
                V p=V.Lerp(V.Lerp(start,mid,t),V.Lerp(mid,tip,t),t);
                float w=width*(.03f+Pow(Max(0,Sin(PI*Pow(t,.79f))),.68f));
                V a=p+normal*w,b=p-normal*w,c=p+back*(.018f+w*.68f);
                if(j>0){
                    Poly(a0,a,c,col,c0);Poly(c0,c,b,Tint(col,.73f),b0);
                    Poly(a0,c0,c,col,a);Poly(c0,b0,b,Tint(col,.73f),c);
                    if(ridge)Rod(c0,c,width*.052f,width*.046f,bronze,5);
                }
                a0=a;b0=b;c0=c;
            }
        }
        void Robe(V p,float h,float w,Color32 c,int flutes){
            V[] prev=null;
            for(int j=0;j<10;j++){
                var ring=new V[flutes*4];
                float t=j/9f;float r=w*(.54f+.5f*Pow(1-t,1.65f));
                for(int i=0;i<ring.Length;i++){
                    float a=2*PI*i/ring.Length;
                    float fold=.119f*Cos(a*flutes+t*1.34f)+.041f*Cos(a*flutes*2-2*t);
                    V u=Rad(a+.073f*Sin(t*4+a*2));
                    u.z*=.81f;
                    ring[i]=p+Y*h*(t+.026f*Sin(a*5)*Pow(1-t,3))+u*r*(1+fold);
                }
                if(prev!=null)Join(prev,ring,c);
                if(j==0)Lid(ring,p,c,false);
                if(j==9)Lid(ring,p+Y*h,c,true);
                prev=ring;
            }
        }
        public void Angel(){
            // Relief attached to the wall above the portal. The broken side ends in short primaries.
            V crown=new V(0,12.06f,185.18f);
            Lathe(crown,front,voidTint,48,-.012f,2.38f,.06f,2.38f);
            foreach(float r in new[]{1.14f,1.24f,1.64f,1.91f,2.24f})
                Hoop(crown+back*.15f,front,r,r,.039f,r>1.6f?amberGlass:bronze,68);
            for(int j=0;j<64;j++){
                V u=XY(j*PI/32);V p=crown+back*.163f;
                Rod(p+u*1.25f,p+u*(j%4==0?3.46f:j%2==0?2.89f:2.26f),.055f,.012f,bronze,6);
                if(j%2==0)Orb(p+u*2.24f,V.one*.066f,emberGold);
            }
            V foot=new V(0,6.18f,183.51f);
            for(int j=0;j<4;j++)Box(foot+Y*(j*.16f-.52f),new V(3.43f+j*.52f,.18f,2.46f+j*.35f),j==2?bronze:basalt,I,.061f);
            for(int j=-7;j<=7;j++)Box(foot+new V(j*.31f,-.41f,-1.45f),new V(.176f,.55f,.34f),stone,I,.035f);
            Robe(foot,4.08f,1.56f,stone,22);
            Orb(foot+Y*4.29f,new V(1.14f,1.24f,.778f),stone);
            V head=foot+Y*5.76f+back*.16f;
            Orb(head,new V(.82f,.981f,.77f),chalk,Q.Euler(17,0,0),20);
            Orb(head+back*.406f-Y*.116f,new V(.557f,.67f,.42f),voidTint,Q.Euler(16,0,0),18);
            Star(head+back*.85f-Y*.139f,.405f,10,bronze,emberGold);
            Star(foot+Y*4.44f+back*.844f,.623f,12,bronze,ruby);
            for(int s=-1;s<=1;s+=2){
                for(int row=0;row<3;row++)for(int k=0;k<16;k++){
                    float t=k/15f;
                    float cut=s<0&&k>6?1f-((k%4==0)?.41f:.22f)*t:1;
                    float w=(11.82f-2.27f*row)*cut;
                    V root=foot+new V(s*(.55f+t*1.33f),3.52f+t*1.32f,.98f-row*.34f);
                    V mid=foot+new V(s*(4.16f+2.01f*t),1.86f+t*2.36f,.51f-row*.39f);
                    V end=foot+new V(s*w*(.78f+.22f*Sin(t*PI*.86f)),1.15f+7.17f*t-.49f*row-(1-cut)*4,.65f-row*.64f);
                    Plume(root,mid,end,.417f-row*.055f,Tint(row==0?slate:row==1?stone:chalk,.78f+.21f*t),k%3==0);
                }
                V arm=foot+new V(s*.83f,4.62f,-.18f),elbow=foot+new V(s*2.01f,4.35f,-.58f),hand=foot+new V(s*2.86f,5.48f,-.78f);
                Rod(arm,elbow,.67f,.482f,stone,18);Rod(elbow,hand,.49f,.31f,stone,16);
                Orb(elbow,new V(.59f,.61f,.59f),chalk);Orb(hand,V.one*.313f,stone);
                for(int j=0;j<5;j++)Rod(hand+X*(j-2)*.083f,hand+Y*(.33f+.068f*(2-Abs(j-2)))+X*(j-2)*.124f,.072f,.051f,stone,8);
                for(int j=0;j<5;j++){
                    V shoulder=arm+new V(s*.033f*j,.35f-.074f*j,-.28f);
                    Plume(shoulder,elbow+new V(s*.19f,-1-j*.35f,-.21f),hand-Y*(.17f+j*.065f),.159f,j==4?bronze:ash,true);
                }
                V bead=foot+new V(s*2.87f,2.66f,-.74f);
                Rod(hand-Y*.28f,bead,.028f,.028f,brass);
                Star(bead,.5f,12,bronze,s<0?ruby:blue);
                for(int j=0;j<3;j++){
                    V next=head+new V(s*.62f,.22f,-.53f);
                    for(int i=1;i<=26;i++){
                        float t=i/26f;
                        V p=foot+new V(s*(.58f+.093f*j+.83f*t*t+.11f*Sin(t*PI*3)),6.01f-5.92f*t,-.58f-.56f*t*t-.06f*j);
                        Rod(next,p,.042f,.041f,j==1?bronze:chalk,6);next=p;
                    }
                }
            }
        }
        int fabricStart=-1;
        float fabricHeight;
        public void Flag(float h,float w){
            Rod(-X*w*.63f,X*w*.63f,.062f,.062f,bronze);
            fabricStart=pos.Count;fabricHeight=h;
            V Point(int i,int j){
                float a=i/20f-.5f,b=j/23f;
                if(j==23)b-=.035f*Pow(Abs(Sin(17.53f*i)),8);
                return X*(a*w)+back*(.12f+.113f*Sin(25*a+3*b)+.16f*b*Sin(7*a+4*b))-Y*b*(h-Abs(a)*1.24f);
            }
            for(int i=0;i<20;i++)for(int j=0;j<23;j++){
                Color32 c=(i==1||i==18||j==21||j>3&&j<15&&(i==9||i==10)||j==8&&i>=5&&i<=14)?bronze:silk;
                V a=Point(i,j),b=Point(i+1,j),d=Point(i,j+1),e=Point(i+1,j+1);
                Poly(a,b,e,c,d);Poly(a,d,e,c,b);
            }
        }
        public void Chapter(){
            for(int s=-1;s<=1;s+=2){
                Pier(new V(s*6.51f,0,146.48f),15.98f,.58f);
                for(int j=0;j<4;j++){
                    V p=new V(16.2f*s,0,152+10*j);
                    Pier(p,15.92f,.777f);
                    for(int k=0;k<3;k++){
                        V a=p+Y*(7.5f+.18f*k);
                        Lathe(a,I,k==1?brass:chalk,12,0,.92f,.103f,.97f,.15f,.93f);
                    }
                    if(j<3){
                        for(int k=0;k<20;k++){
                            V Pt(int f)=>p+Z*(5-5*Cos(PI*f/20))+Y*(8.52f+6.46f*Sin(PI*f/20));
                            Rod(Pt(k),Pt(k+1),.213f,.212f,basalt);
                            Rod(Pt(k)-X*s*.17f,Pt(k+1)-X*s*.17f,.044f,.044f,bronze,6);
                        }
                    }
                }
                for(int j=0;j<7;j++){
                    V basePt=new V(s*(3.74f+j*1.72f),0,185.37f);
                    Arch(basePt,.683f,1.49f,.91f,.139f,.33f,stone,true);
                    Arch(basePt+back*.06f,.522f,1.52f,.77f,.059f,.19f,bronze);
                    Box(basePt+Y*.64f+back*.104f,new V(1.25f,.15f,.52f),basalt,I,.025f);
                    for(int k=-2;k<=2;k++)Candle(basePt+new V(k*.195f,.734f,-.183f),R(.19f,.6f));
                }

            }
            // Ceiling ribs on the two sides of the clerestory.
            for(int j=0;j<4;j++)for(int s=-1;s<=1;s+=2){
                V high=new V(0,15.56f,148.1f+9.32f*j);
                for(int k=0;k<28;k++){
                    V Pt(int f)=>high+new V(s*6.7f*Sin(f*PI/28),-1.53f*Sin(f*PI/28),9.32f*f/28);
                    Rod(Pt(k),Pt(k+1),.085f,.084f,brass,6);
                }
                Rod(high,high+Z*9.32f,.073f,.073f,bronze,6);
            }
            for(int j=0;j<5;j++){
                V a=new V(0,15.39f,148.1f+9.32f*j);
                Hoop(a,I,.86f,.86f,.059f,brass,32);
                for(int k=0;k<12;k++)Rod(a-Y*.28f,a+Rad(k*PI/6)*1.21f,.077f,.033f,bronze);
            }
            Box(new V(0,8.12f,189.12f),new V(7.23f,.25f,6.83f),slate);
            foreach(float z in new[]{155f,166f}){
                Box(new V(-18,10,z),new V(.6f,12,2.015f),ash);
            }
        }
        public void WestWindow(){
            Arch(V.zero,5.9f,5.86f,3.01f,.43f,.45f,ash);
            Arch(back*.13f,5.84f,5.88f,2.91f,.107f,.262f,bronze);
            Wheel(Y*12.11f,2.84f,false);
            for(int s=-1;s<=1;s+=2){
                Lancet(X*s*12.74f+Y*3.13f,1.52f,10.64f,1);
                Lancet(X*s*8.74f+Y*4.24f,1.31f,8.59f,3);
            }
        }
        public void ShrineFloor(){
            foreach(float r in new[]{4.64f,4.79f,5.47f,6.33f}){
                Hoop(V.zero,I,r,r,.024f,bronze,120);
            }
            for(int k=0;k<48;k++){
                V a=Rad(k*PI/24),b=Rad((k+1)*PI/24);
                Poly(a*4.84f,Rad(PI*(k+.5f)/24)*5.39f,b*4.84f,k%4==0?bronze:iron);
                V v=Rad(PI*(k+.5f)/24);
                Rod(a*5.46f,v*6.26f,.021f,.02f,brass,5);Rod(v*6.26f,b*5.46f,.021f,.02f,brass,5);
            }
        }
        public void Manuscript(bool seal,bool book){
            if(seal){
                Lathe(V.zero,front,iron,32,-.04f,.45f,.04f,.44f);
                Star(back*.065f,.45f,16,bronze,ruby);
                Hoop(back*.04f,front,.45f,.45f,.029f,amberGlass,32);return;
            }
            if(book){
                Box(V.zero,new V(.56f,.103f,.41f),pale,I,.012f);
                for(int s=-1;s<=1;s+=2)Box(Y*s*.062f,new V(.59f,.026f,.44f),silk,I,.009f);
                for(int s=-1;s<=1;s+=2)Box(X*s*.234f,new V(.032f,.181f,.45f),brass,I,.008f);
                Hoop(Y*.089f,I,.112f,.112f,.012f,amberGlass,18);
                for(int j=0;j<4;j++)Bar(Y*.092f,Y*.092f+Rad(PI*j/2)*.103f,.018f,.018f,bronze);
            }else{
                Lathe(V.zero,Q.Euler(0,0,90),pale,16,-.285f,.088f,.29f,.088f);
                Lathe(V.zero,Q.Euler(0,0,90),silk,14,-.066f,.1f,.066f,.1f);
                Star(back*.113f,.095f,8,bronze,ruby);
                for(int s=-1;s<=1;s+=2)Hoop(X*s*.22f,Q.Euler(0,0,90),.092f,.092f,.011f,brass,12);
            }
        }
        public void Effigy(int kind){
            bool soul=kind==1,guardian=kind==2,priest=kind==3,warden=kind==4,statue=kind==5;
            bool high=guardian||priest||warden;
            Color32 suit=soul?new Color32(95,133,156,54):statue?stone:priest?silk:high?slate:ash;
            Color32 edge=soul?blue:statue?chalk:high?bronze:iron;
            Color32 eye=soul?blue:statue?ash:emberGold;
            for(int s=-1;s<=1;s+=2){
                V a=new V(s*.155f,.955f,0),b=new V(s*.19f,.504f,.055f*s-.055f),c=new V(s*.222f,.132f,.144f*s);
                Rod(a,b,.156f,.105f,suit);Rod(b,c,.114f,.081f,iron);
                Orb(b,new V(.123f,.136f,.139f),edge);
                Orb(c+back*.064f-Y*.033f,new V(.117f,.114f,.226f),iron);
            }
            if(high||soul||statue)Robe(Y*.023f,1.15f,.482f,suit,high?13:10);
            else Robe(Y*.589f,.42f,.314f,charred,7);
            Lathe(V.zero,I,suit,16,.88f,.258f,1.082f,.217f,1.35f,.348f,1.491f,.315f,1.566f,.16f);
            Lathe(V.zero,I,edge,14,.975f,.259f,1.024f,.277f,1.064f,.251f);
            Orb(new V(0,1.67f,-.062f),new V(.238f,.28f,.235f),suit);
            Orb(new V(0,1.658f,-.189f),new V(.174f,.213f,.151f),voidTint);
            for(int s=-1;s<=1;s+=2){
                V sh=new V(s*.353f,1.412f,0);
                V elbow=new V(s*.478f,1.037f,-.052f);
                V fist=high?new V(s*(s<0?.58f:.337f),s<0?1.09f:.837f,-.348f):new V(s*.232f,1.13f,-.443f);
                Rod(sh,elbow,.133f,.087f,suit);Rod(elbow,fist,.112f,.064f,suit);
                Orb(fist,new V(.074f,.089f,.071f),edge);
                for(int k=0;k<(high?3:1);k++){
                    V shoulder=sh+new V(s*.036f*k,-.05f*k,0);
                    Orb(shoulder,new V(.207f,.135f,.211f),k==0?edge:suit,Q.Euler(0,0,-s*16));
                }
                V brow=new V(.141f*s,1.703f,-.307f);
                Rod(brow,new V(0,1.69f,-.361f),.018f,.014f,edge);
                Orb(new V(.073f*s,1.661f,-.329f),new V(.039f,.014f,.021f),eye);
                if(high){
                    for(int j=0;j<3;j++){
                        V bud=sh+new V(s*(.055f+j*.059f),.104f,.069f*(j-1));
                        Rod(bud,bud+Y*(.266f-j*.053f)+X*s*.144f,.058f,.003f,bronze);
                    }
                    Rod(new V(s*.208f,1.83f,0),new V(s*.312f,2.185f,.037f),.086f,.006f,edge);
                    Bar(sh+back*.17f,Y*1.14f+back*.281f,.044f,.054f,brass);
                }
            }
            if(high||soul||statue){
                Star(Y*1.257f+back*.343f,.144f,10,edge,eye);
                if(!warden)Hoop(Y*1.742f+Z*.159f,front,.427f,.427f,.021f,edge,32);
                if(guardian||priest)for(int j=0;j<=16;j++){
                    V a=XY(j*PI/16),p=Y*1.742f+Z*.159f;
                    Rod(p+a*.413f,p+a*(j%2==0?.579f:.487f),.022f,.003f,bronze);
                }
                if(high){
                    V origin=new V(-.58f,0,-.344f);
                    Lathe(origin,I,charred,10,0,.033f,1.96f,.033f);
                    if(warden){
                        Rod(origin+Y*1.85f,origin+Y*2.35f,.123f,.005f,bronze);
                        Box(origin+Y*1.88f-X*.141f,new V(.315f,.32f,.048f),iron,Q.Euler(0,0,45),.02f);
                    }else Star(origin+Y*1.94f,.217f,10,bronze,eye);
                    Lathe(Y*1.754f,I,bronze,14,0,.238f,.043f,.241f,.092f,.21f);
                }
            }
        }
        public void Beast(){
            Orb(Y*.517f,new V(.341f,.335f,.744f),slate);
            Orb(new V(0,.521f,-.751f),new V(.298f,.256f,.35f),basalt);
            Orb(new V(0,.462f,-1.03f),new V(.174f,.129f,.217f),charred);
            for(int i=0;i<8;i++){
                V a=new V(0,.796f-.086f*Abs(i-3)*.51f,i*.18f-.716f);
                Rod(a,a+Y*(.394f-.037f*i)+Z*.25f,.104f,.007f,i%2==0?iron:ash);
            }
            for(int s=-1;s<=1;s+=2){
                Orb(new V(s*.153f,.586f,-1.018f),new V(.054f,.034f,.046f),amberGlass);
                Rod(new V(s*.17f,.671f,-.745f),new V(s*.255f,.937f,-.464f),.092f,.003f,stone);
                for(int k=0;k<4;k++){
                    V a=new V(s*.24f,.59f,-.43f+.276f*k);
                    V b=new V(s*.617f,.76f,-.68f+.421f*k),tip=new V(s*.831f,.01f,-.91f+.56f*k);
                    Rod(a,b,.099f,.061f,ash);Rod(b,tip,.085f,.009f,iron);Orb(b,V.one*.099f,brass);
                    Rod(a+Y*.081f,a-X*s*.11f+Y*.191f,.036f,.011f,ruby);
                }
            }
        }
        // The narrow cot abuts the stone wall. The two edges of the quilt hang independently.
        void Cot(V p){
            Color32 linen=new Color32(187,157,120,54), damask=new Color32(98,24,31,54);
            Box(p+Y*.406f,new V(1.09f,.192f,2.14f),charred,I,.033f);
            Box(p+Y*.541f,new V(1.078f,.165f,2.086f),linen,I,.063f);
            for(int s=-1;s<=1;s+=2){
                V a=p+Z*s*1.013f;
                float h=s<0?.65f:1.04f;
                Box(a+Y*((.31f+h)*.5f),new V(1.056f,h-.31f,.068f),oak,I,.032f);
                for(int j=-1;j<=1;j+=2){
                    V post=a+X*j*.504f;
                    Lathe(post,I,oak,12,0,.068f,.087f,.068f,.136f,.046f,.314f,.056f,.373f,.073f,h,.061f,h+.116f,.032f);
                    Hoop(post+Y*(h+.02f),I,.061f,.061f,.009f,brass,12);
                    Orb(post+Y*(h+.105f),new V(.057f,.079f,.057f),brass);
                }
                for(int j=0;j<2;j++)
                    Box(a+Y*(h-.139f+.115f*j)-Z*s*.031f,new V(.943f,.03f,.025f),brass);
            }
            // A gathered linen case with a raised welt and a shallow depression.
            V cushion=p+Z*.687f+Y*.725f; Q tilt=Q.Euler(-6,4,0);
            V Cushion(float a,float b,float face){
                float rim=Pow(Abs(a*b),4);
                float h=Pow(Max(0,(1-a*a)*(1-b*b)),.52f);
                float crease=Cos(a*22+b*5)*.009f*(1-h);
                float y=h*(.132f-.039f*Exp(-7*(a*a+b*b)));
                return cushion+tilt*new V(a*(.464f-.036f*b*b),face*y+crease+.022f*rim,b*(.271f-.021f*a*a));
            }
            for(int i=0;i<24;i++)for(int j=0;j<16;j++){
                float a=i/12f-1,b=j/8f-1,c=(i+1)/12f-1,d=(j+1)/8f-1;
                V A=Cushion(a,b,1),B=Cushion(a,d,1),C=Cushion(c,d,1),D=Cushion(c,b,1);
                Poly(A,B,C,linen,D);
                Poly(Cushion(a,b,-1),Cushion(c,b,-1),Cushion(c,d,-1),Tint(linen,.86f),Cushion(a,d,-1));
                if(i==0)Rod(A,B,.009f,.009f,chalk,6);
                if(i==23)Rod(D,C,.009f,.009f,chalk,6);
                if(j==0)Rod(A,D,.009f,.009f,chalk,6);
                if(j==15)Rod(B,C,.009f,.009f,chalk,6);
            }
            V Quilt(int i,int j){
                float a=i/20f-1,b=j/30f;
                float side=Clamp01((Abs(a)-.782f)/.218f);
                float y=.672f+.013f*Cos(a*22+b*8)+.016f*Sin(a*13-b*7.4f)+.008f*Sin(a*38+b*11);
                y+=.029f*(1-a*a)-Pow(side,1.58f)*(.372f+.052f*Sin(11*b+4*a));
                float x=.603f*Sin(a*1.532f)+.014f*side*Cos(25*b);
                return p+new V(x,y,-.934f+b*1.293f+.043f*Sin(6.6f*a+b));
            }
            for(int i=0;i<40;i++)for(int j=0;j<30;j++){
                var c=j==24||j==28||i==1||i==38?brass:j>24||j<3?silk:damask;
                V a=Quilt(i,j),b=Quilt(i,j+1),d=Quilt(i+1,j+1),e=Quilt(i+1,j);
                Poly(a,b,d,c,e);Poly(a,e,d,c,b);
                if(j==29)Rod(b,d,.023f,.023f,silk,6);
                if(i==39&&j%2==0)Rod(d,d-Y*.047f,.007f,.005f,brass,5);
            }
        }
        public void Study(){
            V p=new V(-20.5f,0,166);
            Box(p+Y*.767f,new V(1.63f,.109f,.94f),oak,I,.022f);
            for(int s=-1;s<=1;s+=2)for(int u=-1;u<=1;u+=2){
                Lathe(p+new V(s*.599f,0,u*.31f),I,oak,10,0,.077f,.129f,.056f,.23f,.077f,.514f,.045f,.74f,.088f);
            }
            Candle(p+Y*.824f+X*.54f+Z*.174f,.412f);
            V q=p+Y*.842f-X*.561f;
            Lathe(q,I,brass,10,0,.138f,.036f,.137f,.048f,.079f,.188f,.022f,.332f,.084f,.362f,.131f,.39f,.128f);
            for(int j=0;j<5;j++)Rod(q+Rad(j*PI*.4f)*.104f,q+Rad(j*PI*.4f)*.104f+Y*.37f,.013f,.013f,iron);
            Cot(new V(-22.04f,0,167.5f));
            for(int s=-1;s<=1;s+=2){
                V end=p+X*.672f*s;
                for(int j=0;j<3;j++)
                    Box(end+Y*.68f+Z*((j-1)*.274f),new V(.147f,.097f,.252f),Tint(oak,.64f+.09f*j),I,.009f);
                V grip=end+X*s*.085f+Y*.683f;
                Hoop(grip,Q.Euler(0,0,90),.036f,.06f,.007f,brass,15);
                for(int u=-1;u<=1;u+=2)Orb(grip+Z*.048f*u,V.one*.014f,brass);
                Box(p+Y*.685f+Z*.394f*s,new V(1.47f,.121f,.031f),charred,I,.009f);
                Box(p+Y*.658f+Z*.416f*s,new V(1.47f,.011f,.016f),brass);
            }
            V note=p+new V(.432f,.828f,-.2f);
            Box(note,new V(.217f,.009f,.264f),new Color32(199,175,124,111),Turn(-17),.003f);
            for(int i=0;i<8;i++){
                V a=note+Turn(-17)*new V(-.078f,.006f,.084f-i*.021f);
                Bar(a,a+Turn(-17)*X*R(.071f,.159f),.002f,.003f,charred);
            }
            Orb(note+new V(.028f,.011f,-.079f),new V(.034f,.009f,.034f),cloth,I,12);
            V roll=p+new V(-.275f,.878f,.288f);
            Lathe(roll,Q.Euler(0,9,90),new Color32(212,188,133,111),14,-.223f,.041f,.223f,.041f);
            Hoop(roll,Q.Euler(0,9,90),.045f,.045f,.009f,cloth,14);
            V desk=new V(-21.61f,0,157);
            Box(desk+Y*1.342f,new V(2.57f,.116f,.997f),oak,I,.027f);
            for(int s=-1;s<=1;s+=2){
                Box(desk+Y*.869f+X*s*.966f,new V(.39f,.915f,.782f),charred,I,.041f);
                Candle(desk+X*s*.93f+Y*1.41f,.447f);
                for(int i=0;i<4;i++){
                    V h=desk+X*s*.966f+Y*(.515f+i*.21f)-Z*.47f;
                    Orb(h,V.one*.031f,bronze);
                    Hoop(h-Y*.039f,front,.052f,.047f,.008f,brass,12);
                }
                for(int i=0;i<4;i++)Box(desk+X*s*.966f+Y*(.515f+i*.21f)-Z*.415f,new V(.328f,.176f,.096f),oak,I,.018f);
            }
            for(int i=0;i<3;i++){
                V stack=desk+X*.351f+Z*.186f+Y*(1.457f+i*.108f);
                var angle=Turn(i*9);
                Box(stack,new V(.51f,.076f,.313f),new Color32(175,144,106,111),angle,.012f);
                var cover=i==1?inkBlue:cloth;
                Box(stack+angle*X*.247f,new V(.036f,.099f,.335f),cover,angle,.015f);
                foreach(int s in new[]{-1,1}){
                    Box(stack+Y*s*.043f,new V(.535f,.018f,.333f),cover,angle,.004f);
                    Box(stack+angle*new V(.256f,0,.118f*s),new V(.027f,.103f,.013f),brass,angle,.004f);
                }
            }
            V chair=desk+Z;
            Box(chair+Y*.985f,new V(.82f,.138f,.74f),oak,I,.026f);
            Box(chair+Y*1.545f+Z*.337f,new V(.8f,1.19f,.125f),charred,I,.032f);
            Star(chair+Y*1.746f+Z*.242f,.25f,8,brass,ruby);
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
                Lathe(chair+X*.339f*s+Z*.305f*t,I,oak,8,.4f,.053f,.952f,.061f,1.03f,.056f,t==1?2.23f:1.28f,.044f);
        }
        public void ArcDoor(){
            Arch(V.zero,1,3.8f,1.49f,.193f,.33f,stone);
            Arch(back*.061f,1.28f,3.79f,1.81f,.069f,.29f,brass);
            Star(Y*4.44f+back*.121f,.453f,8,bronze,amberGlass);
            for(int s=-1;s<=1;s+=2)Pier(X*s*1.32f,3.7f,.165f);
        }
        public void Passage(){
            Arch(V.zero,4.44f,6.17f,4.67f,.54f,.96f,basalt);
            Arch(back*.21f,4.31f,6.17f,4.49f,.148f,.68f,bronze);
            foreach(int s in new[]{-1,1}){
                Pier(X*s*4.58f,6.29f,.48f);Finial(X*s*4.58f+Y*6.28f,1.82f);
                V end=X*s*3.82f+Y*4.43f;
                Rod(end+X*s*.83f,end,.069f,.059f,iron);Lantern(end);
            }
            Star(Y*10.47f+back*.626f,.72f,10,bronze,amberGlass);
        }
        public void WallShrine(){
            Lancet(Y*.66f,.834f,3.219f,1);
            for(int s=-1;s<=1;s+=2){
                Pier(X*s*1.31f,4.35f,.159f);Finial(X*s*1.31f+Y*4.35f,.94f);
            }
        }
        public void CoalBowl(){Brazier();}
        public void Icon(){
            Lathe(V.zero,I,basalt,12,0,1,.26f,1,.41f,.76f,1.18f,.69f,1.27f,.83f,1.42f,.78f);
            for(int j=0;j<16;j++){
                V a=Rad(j*PI/8);
                Rod(a*.711f+Y*.41f,a*.696f+Y*1.22f,.054f,.055f,brass);
                Candle(a*1.078f,R(.22f,.54f));
            }
        }
        public void Sigil(){
            Star(V.zero,.14f,8,brass,emberGold);
        }
        public void Binding(){
            for(int s=-1;s<=1;s+=2){
                V At(float f)=>new V(-3+f*2.81f,.45f+1.26f*f-1.09f*Sin(PI*f)*.41f,s*(1-f)*.816f);
                Lathe(At(0)-Y*.45f,I,iron,10,0,.27f,.17f,.25f,.29f,.123f,.75f,.133f,.83f,.01f);
                for(int i=0;i<25;i++){
                    V p=At(i/25f),q=At((i+1)/25f);
                    Hoop((p+q)*.5f,Q.FromToRotation(X,(q-p).normalized)*Q.Euler(i%2*79,0,0),.089f,.049f,.015f,iron,9);
                }
            }
        }
        // Layered basalt horizons. Low-frequency ridges remain in silhouette even at the far clip.
        public void Caldera(){
            V centre=new V(5,0,81);
            V Node(int i,int band){
                float a=i*PI/122;
                float r=139+band*14+11*Sin(7*a+.42f*band)+9*Cos(13*a);
                float y=band==0?-4:(band*.91f+Pow(band,1.27f)*(.41f+PerlinNoise(3+Cos(a)*8,13+Sin(a)*8)*1.32f));
                y+=band==0?0:band*(.365f*Sin(a*18+band*.09f)+.28f*Cos(a*37)+.15f*Sin(78*a));
                return centre+Rad(a)*r+Y*y;
            }
            for(int i=0;i<244;i++)for(int j=0;j<13;j++){
                V a=Node(i,j),b=Node(i+1,j),c=Node(i+1,j+1),d=Node(i,j+1);
                Poly(a,b,c,slate);Poly(c,d,a,grey);
            }
            for(int k=0;k<217;k++){
                float a=2*PI*k/217;
                V q=centre+Rad(a)*R(128,197);
                float h=R(18,54)*(1+.25f*Sin(a*17));
                Chip(q+Y*(.22f*h),new V(R(26,54),h,R(29,62)),Tint(ash,R(.55f,1.21f)),Q.Euler(R(-15,15),k*34,R(-18,18)));
            }
            Box(new V(0,-5,83),new V(445,2,450),slate);
        }
        public void Tenement(float w,float h,float dep){
            V a=new V(0,h,0);
            Box(Y*(h*.5f-2),new V(w,h+4,dep),Tint(stone,R(.55f,.94f)));
            float rise=R(2.4f,5.1f);
            for(int s=-1;s<=1;s+=2){
                V edge=Y*h+Z*s*(dep*.5f+.41f);
                Beam(edge,Y*(h+rise),w+.83f,.41f,slate);
                V end=X*s*(w*.5f-.06f)+Y*h;
                Poly(end+Z*dep*.5f,end-Z*dep*.5f,end+Y*rise,ash);
                Box(edge,new V(w+.51f,.31f,.45f),basalt);
                V endWall=X*s*(w*.5f+.03f);
                for(int lvl=0;lvl<3;lvl++){
                    Box(endWall+Y*(h-lvl*2.7f-.131f),new V(.25f,.176f,dep+.14f),slate);
                    for(int f=-1;f<=1;f++){
                        V frame=endWall+Y*(h-lvl*2.7f-1.42f)+Z*f*dep*.288f;
                        Box(frame,new V(.157f,1.56f,.994f),basalt);
                        Box(frame+X*s*.046f,new V(.115f,1.26f,.674f),R(0,1)<.27f?Tint(amberGlass,.64f):voidTint);
                        Box(frame+X*s*.12f,new V(.073f,1.28f,.067f),charred);
                        Box(frame+X*s*.12f+Y*.24f,new V(.071f,.086f,.68f),charred);
                        Box(frame-Y*.8f,new V(.36f,.134f,1.144f),stone);
                    }
                }
                for(int t=-1;t<=1;t+=2){
                    Box(endWall+Z*t*(dep*.5f-.25f)+Y*(h*.5f),new V(.35f,h,.38f),slate);
                    Beam(endWall+Y*h+Z*t*dep*.5f,endWall+Y*(h+rise),.19f,.32f,stone);
                }
                Box(endWall+Y*(h+rise*.35f),new V(.18f,.95f,.71f),voidTint);
                Box(endWall+Y*(h+rise*.35f),new V(.22f,.13f,.76f),charred);
                Box(edge-Y*2.75f,new V(w+.16f,.134f,.93f),slate);
                for(int j=1;j<=6;j++){
                    V roof=V.Lerp(edge,Y*(h+rise),j/7f)+Y*.21f;
                    Box(roof,new V(w+.836f,.087f,.137f),Tint(slate,.73f+.053f*j));
                }
                V mullion=endWall+X*s*.15f+Y*(h+rise*.365f);
                Rod(mullion-Y*.55f,mullion+Y*.56f,.049f,.044f,stone,5);
                Box(mullion+Y*.36f,new V(.124f,.086f,1.08f),chalk);
                Box(mullion-Y*.574f,new V(.241f,.123f,1.142f),slate);
                for(int corner=-1;corner<=1;corner+=2){
                    V stand=mullion+Z*.418f*corner;
                    Box(stand,new V(.145f,1.13f,.106f),basalt);
                    Bar(stand+Y*.53f,mullion+Y*.876f,.102f,.136f,basalt);
                }
                for(int l=0;l<3;l++){
                    for(int i=-2;i<=2;i++){
                        if(R(0,1)<.27f)continue;
                        V p=a+Z*s*(dep*.5f+.061f)+X*(i*w*.164f)-Y*(1.8f+l*2.7f);
                        Box(p,new V(.64f,1.35f,.19f),R(0,1)<.22f?Tint(amberGlass,R(.38f,.76f)):voidTint);
                        Box(p+Z*s*.109f+Y*.182f,new V(.696f,.073f,.074f),ash);
                        if(l==0){
                            Box(p+Z*s*.11f,new V(.053f,1.37f,.066f),charred);
                            Box(p-Y*.739f+Z*s*.08f,new V(1.09f,.133f,.334f),stone);
                        }
                    }
                }
            }
            Box(a+new V(w*.287f,1.86f,-1.62f),new V(1.05f,7.24f,.83f),basalt);
            Box(a+new V(w*.287f,5.52f,-1.62f),new V(1.31f,.413f,1.13f),stone);
        }
        public void Belfry(float h,float r){
            Lathe(V.zero,I,basalt,10,-4,r*1.33f,h*.63f,r,h*.68f,r*1.19f,h*.735f,r*1.035f,h,r*.98f,h+.46f,r*1.26f);
            for(int k=0;k<10;k++){
                V d=Rad(k*PI/5);
                Q q=Q.LookRotation(d);
                Box(d*r*1.037f+Y*.856f*h,new V(r*.281f,.18f*h,.164f),k%3==0?Tint(ruby,.8f):voidTint,q);
                V p=Rad((k+.5f)*PI/5)*r;
                Lathe(p,I,ash,5,h*.691f,.251f,h+.62f,.211f,h+r*.853f,.014f);
            }
            float t=R(1.47f,3.8f);
            Lathe(Y*h,I,slate,10,.5f,r*1.16f,1.67f,r*.843f,r*t,.216f,r*t+2,.018f);
            Lathe(Y*h,I,stone,10,1.2f,r*1.058f,1.51f,r*1.082f);
            Rod(new V(-.79f,h+r*t+.73f,0),new V(.79f,h+r*t+.73f,0),.09f,.09f,bronze);
        }
        public void Aqueduct(){
            for(int i=-5;i<=5;i++){
                V a=X*i*11.4f;
                Arch(a-Y*4,5.17f,15.43f,6.32f,1.19f,3.3f,ash);
                for(int s=-1;s<=1;s+=2){
                    V p=a+X*s*5.7f;
                    Box(p+Y*7,new V(1.82f,22,4.44f),basalt);
                    Box(p+Y*10.91f,new V(2.28f,.83f,4.97f),stone);
                    Lathe(p,I,stone,7,18,.791f,21,.628f,22.83f,.03f);
                }
                V Pt(float t,int s)=>a+new V(s*5.2f*(1-t*t),11.41f+6.32f*t,-1.567f);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<9;j++){
                    V p=Pt(j/9f,s),q=Pt((j+1)/9f,s);
                    Poly(p,q,new V(q.x,18.55f,q.z),ash,new V(p.x,18.55f,p.z));
                }
                Box(a+Y*18.44f,new V(11.46f,1.4f,4.2f),stone);
                Box(a+Y*19.36f,new V(11.45f,.73f,3.43f),basalt);
            }
        }
        public void Drift(float span){
            for(int k=0;k<28;k++){
                var a=new V(R(-span,span),0,R(-2.31f,2.31f));float h=R(1.19f,6.43f);
                Chip(a+Y*h*.22f,new V(R(1.5f,6),h,R(2,7)),Tint(basalt,R(.68f,1.16f)),Q.Euler(12,k*41,7));
            }
        }
        public void Veil(){
            V Point(int i,int s){float t=i/25f;return new V(s*1.666f*(1-t*t),2.38f+1.53f*t,0);}
            Box(Y*1.19f,new V(3.34f,2.397f,.053f),ruby);
            for(int i=0;i<25;i++)Poly(Point(i,-1),Point(i,1),Point(i+1,1),ruby,Point(i+1,-1));
        }
    }
    void RaiseEclipse(Material relief){
        var shader=Resources.Load<Shader>("CoalHorizon");
        var sky=shader?NewMat(shader,"Ember Valley"):relief;
        var veil=shader?NewMat(shader,"Threshold | smoked glass"):relief;
        if(shader){
            sky.SetTexture("_Quarry",darkStone.GetTexture("_Quarry"));
            veil.SetTexture("_Quarry",darkStone.GetTexture("_Quarry"));veil.SetFloat("_Mode",1);
        }
        // Only the silk material interprets UV.x as a bend weight. Other meshes
        // use real-world timber coordinates, which can run well beyond 0..1.
        var silkWind=new Material(relief){name="Processional silk | wind",hideFlags=HideFlags.DontSave};
        silkWind.SetFloat("_SilkWind",1);materials.Add(silkWind);
        var sets=new Dictionary<string,Mesh>();var seed=903;
        GameObject Add(string label,V p,float yaw,System.Action<Carver> carve,Material m=null,float scale=1,Transform parent=null,bool cast=true){
            if(!sets.TryGetValue(label,out var mesh)){
                var c=new Carver(++seed,m==sky);carve(c);
                mesh=Keep(c.Finish(label));mesh.UploadMeshData(true);sets.Add(label,mesh);
            }
            var go=Part(label,parent?parent:generated.transform);
            if(parent)attachedFigures.Add(go);
            go.transform.localPosition=p;go.transform.localRotation=Q.Euler(0,yaw,0);
            go.transform.localScale=V.one*scale;
            RenderMesh(go,mesh,m?m:relief,cast&&m!=sky);
            return go;
        }
        Transform Find(string name){
            foreach(var r in gameObject.scene.GetRootGameObjects())if(r.name==name)return r.transform;
            return null;
        }
        var env=Find("Environment");var play=Find("Gameplay");
        void Hide(Transform t){if(t)foreach(var r in t.GetComponentsInChildren<MeshRenderer>(true))Conceal(r);}
        if(!env||!play)return;
        Hide(env.Find("Skyline_Hell"));Hide(env.Find("Street_Hell/Outer_Ground_Visual"));
        Add("Basalt horizon",V.zero,0,c=>c.Caldera(),sky);
        var random=new System.Random(807);
        float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
        void Block(V p,float yaw,int n){
            Q rot=Q.Euler(0,yaw,0);
            for(int i=0;i<n;i++){
                int k=random.Next(0,13);
                var a=p+rot*new V(10.2f*(i-(n-1)*.5f),R(-.26f,2.84f),R(-2.35f,2.35f));
                Add("Foundry "+k,a,yaw,c=>c.Tenement(R(8.43f,10.06f),R(7.5f,14.4f),R(7.4f,10.06f)),sky);
            }
        }
        Block(new V(0,0,-37),180,12);Block(new V(-35,0,6),-90,7);
        Block(new V(40,0,-3),90,3);Block(new V(70,0,56),90,12);
        Block(new V(49,0,85),90,3);Block(new V(9,0,67),0,3);
        Block(new V(-51,0,78),-90,10);Block(new V(-18,0,64),0,4);
        Block(new V(-12,0,75),0,4);Block(new V(30,-3.3f,117),0,2);
        Block(new V(-57,0,155),-90,6);Block(new V(36,0,153),90,6);
        Block(new V(3,0,218),0,12);Block(new V(-59,0,43),-90,5);
        for(int i=0;i<30;i++){
            float a=2*PI*i/30;
            V p=new V(Cos(a)*R(97,126),0,78+Sin(a)*R(145,164));
            Add("Keep "+(i%8),p,i*54,c=>c.Belfry(R(17,37),R(3.11f,5.9f)),sky);
            Add("Cliff "+(i%5),p,90-i*12,c=>c.Drift(21),sky);
        }
        Add("Via Cineris",new V(-79,1,73),-90,c=>c.Aqueduct(),sky);
        Add("Via Cineris",new V(90,2,72),90,c=>c.Aqueduct(),sky);
        Add("Via Cineris",new V(1,-2,-66),180,c=>c.Aqueduct(),sky);
        foreach(var p in new V[]{new V(-27,0,58),new V(59,0,68),new V(-43,0,146),new V(35,0,132),new V(15,0,-43),new V(-20,0,-40),new V(66,0,18),new V(-13,0,66),new V(58,0,106),new V(69,0,68)})
            Add("Bell district "+(seed%5),p,56,c=>c.Belfry(R(16,25),R(2.46f,4.17f)),sky);
        // Four gates frame turns. None crosses a walkable path below head height.
        Add("Crown gate",new V(0,0,29),0,c=>c.Passage());
        Add("Crown gate",new V(33,.81f,80),0,c=>c.Passage());
        Add("Crown gate",new V(-33,.81f,98),0,c=>c.Passage());
        Add("Crown gate",new V(20,1.81f,93),-90,c=>c.Passage());
        foreach(int s in new[]{-1,1}){
            for(int i=0;i<5;i++){
                float z=63.5f+6.6f*i;
                var a=new V(33+s*4.49f,Max(.81f,3-(z-60)*.11f),z);
                Add("Lava road shrine",a,s*90,c=>c.WallShrine());
            }
            Add("Lava road shrine",new V(4.83f*s,0,26),90*s,c=>c.WallShrine());
            Add("Lava road shrine",new V(4.83f*s,0,32.15f),90*s,c=>c.WallShrine());
            Add("Lava road shrine",new V(12.78f*s,0,137.56f),90*s,c=>c.WallShrine());
            Add("Processional silk",new V(3.83f*s,8.69f,28.46f),0,c=>c.Flag(4.29f,1.14f),silkWind);
            Add("Processional silk",new V(33+3.83f*s,9.5f,79.48f),0,c=>c.Flag(4.29f,1.14f),silkWind);
        }
        Transform old=env.Find("OldChurch_Complete");
        foreach(Transform t in old){
            if(t.name.StartsWith("StainedGlass")||t.name.StartsWith("Keeper_")||t.name=="Inquisition_Desk"||t.name=="Inquisition_Chair"||t.name=="Prop_Brazier")Hide(t);
        }
        Add("The scorched wing",V.zero,0,c=>c.Angel());
        Add("Clustered shafts",V.zero,0,c=>c.Chapter());
        Add("Procession rose",new V(0,0,146.52f),180,c=>c.WestWindow());
        Add("Boss inlay",new V(0,.019f,168),0,c=>c.ShrineFloor(),null,1,null,false);
        Add("Keeper furniture",V.zero,0,c=>c.Study());
        foreach(float z in new[]{155f,166f})Add("Chapter portal",new V(-17.51f,0,z),-90,c=>c.ArcDoor());
        foreach(int s in new[]{-1,1}){
            foreach(float z in new[]{152f,162f,172f,182f})
                Add("Nave silk",new V(15.08f*s,12.13f,z),s*90,c=>c.Flag(6.7f,1.75f),silkWind);
            foreach(float z in new[]{157f,177f})Add("Choir coals",new V(s*15.5f,0,z),0,c=>c.CoalBowl());
        }
        Add("Chapter door",new V(-22.68f,.41f,155),-90,c=>c.Lancet(V.zero,1.06f,4.53f,1));
        Add("Chapter door",new V(-22.68f,.45f,164.24f),-90,c=>c.Lancet(V.zero,1.06f,4.53f,1));
        var statue=env.Find("Street_Hell/Prop_PlazaStatue");Hide(statue);
        Add("Plinth",new V(45.5f,3,56),0,c=>c.Icon());
        Add("The witness",new V(45.5f,4.42f,56),31,c=>c.Effigy(5),null,1.78f);
        foreach(Transform t in play.GetComponentsInChildren<Transform>(true)){
            string id=t.name;
            if(id=="Portal_HellToMortal"){
                Hide(t);
                var passage=Add("Curtain of ash",new V(0,0,185.19f),0,c=>c.Veil(),veil,1,null,false);
                var left=Add("Left leaf",new V(0,0,185.11f),0,c=>c.Shutter(-1));
                var right=Add("Right leaf",new V(0,0,185.11f),0,c=>c.Shutter(1));
                var badge=Add("Sealed",new V(0,1.713f,184.89f),0,c=>c.OathSeal());
                if(Application.isPlaying&&shader){
                    var gate=passage.AddComponent<AshGateLight>();
                    gate.Bind(t.GetComponent<ShengNv.Interaction.PortalTrigger>(),veil,left.transform,right.transform,badge.transform);
                }
                continue;
            }
            if(id=="SoulChains"){Hide(t);Add("Links",new V(31.2f,3,53.5f),0,c=>c.Binding());continue;}
            if(id.StartsWith("Item_")){
                // Match availability even when this visual pass runs after SceneInteractable.Start.
                var item=t.GetComponent<ShengNv.Interaction.SceneInteractable>();
                bool ready=!Application.isPlaying||item==null||!item.def||ShengNv.Core.GameSession.HasFlag(item.def.requiredFlag);
                Hide(t);
                bool book=id.Contains("journal"),seal=id.Contains("seal");
                var visual=Add("Relic "+id,book?-V.up*.202f:V.zero,0,c=>c.Manuscript(seal,book),null,1,t);
                if(!book)visual.transform.localRotation=Q.Euler(-14,0,seal?0:14);
                visual.GetComponent<MeshRenderer>().enabled=ready;
                Add("Relic glint",V.up*(seal?.75f:.434f),0,c=>c.Sigil(),null,.738f,t,false).GetComponent<MeshRenderer>().enabled=ready;
                continue;
            }
            if(!id.StartsWith("Mob_")&&!id.StartsWith("Elite_")&&id!="Boss_guardian"&&id!="NPC_soul")continue;
            Hide(t);bool crawler=id.StartsWith("Mob_Ash");
            int kind=id=="NPC_soul"?1:id=="Boss_guardian"?2:id.Contains("Priest")?3:id.Contains("Warden")?4:0;
            float size=kind==2?1.38f:kind==3?1.591f:kind==4?1.62f:1;
            Add(crawler?"Ash hound":"Vestment "+kind,V.zero,kind==3?90:kind==0||kind==4?180:0,c=>{if(crawler)c.Beast();else c.Effigy(kind);},null,size,t);
            if(kind==2||kind==1)Add("Relic glint",V.up*(kind==2?3.46f:2.5f),0,c=>c.Sigil(),null,1.1f,t,false);
        }
    }
 }
}
