using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;
using ShengNv.Rendering;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

namespace ShengNv.EditorTools
{
 public static partial class MortalDawn
 {
    // All coordinates are in metres. Only the baked, sectioned meshes ship to the player.
    static Material craft;
    static readonly Color iron=C(65,61,54), gilt=C(185,126,56), sepia=C(119,76,45), bone=C(190,169,129),
         ashlar=C(150,145,131), leaf=C(91,106,52), pine=C(53,78,67), russet=C(137,53,36);
    static readonly int[] sides={-1,1};
    static readonly List<Vector4> contacts=new List<Vector4>();
    static void Contact(V p,float x,float z){contacts.Add(new Vector4(p.x,p.z,x,z));}
    static Color Finish(Color tint,float kind){tint.a=kind;return tint;}
    static Color Steel(Color c)=>Finish(c,.39f);
    static Color Wood(Color c,bool vertical=false)=>Finish(c,vertical?.25f:.12f);
    static Color Cloth(Color c)=>Finish(c,.54f);
    static Color Leaf(Color c)=>Finish(c,.8f);
    static Color Marble(Color c)=>Finish(c,1);
    static void Solid(string name,V center,V size){
        var t=new GameObject(name).transform;t.SetParent(root,false);t.position=center;
        t.gameObject.AddComponent<BoxCollider>().size=size;
    }
    sealed partial class Detail
    {
        public void Commit(string label){
            if(pos.Count==0)return;
            var go=Bake("V2_"+label);
            go.GetComponent<MeshRenderer>().sharedMaterial=craft;
        }
        // Eight-sided board section with separate bevels and recessed end faces.
        public void Cut(V p,V dims,float bevel,Color c,Q? tilt=null)
        {
            Q q=tilt??Q.identity;
            V e=dims*.5f;
            float b=Min(bevel,Min(e.x,Min(e.y,e.z))*.78f);
            V Node(int k,int level){
                float h=level==0||level==3?b*.58f:0;
                float y=level==0?-e.y:level==3?e.y:level==1?-e.y+b:e.y-b;
                float sx=k<2||k>5?1:-1,sz=k<4?1:-1;
                return p+q*new V(sx*(e.x-((k%4==0||k%4==3)?h:b)),y,sz*(e.z-((k%4==0||k%4==3)?b:h)));
            }
            for(int k=0;k<8;k++){
                int next=(k+1)%8;
                for(int j=0;j<3;j++)Face(Node(k,j),Node(k,j+1),Node(next,j+1),c,Node(next,j));
                Face(p+q*Y*e.y,Node(next,3),Node(k,3),c);
                Face(p-q*Y*e.y,Node(k,0),Node(next,0),c);
            }
        }
        // A radial profile can be turned around any axis, including horizontal hubs.
        public void Turn(V p,V axis,Color color,int steps,params float[] profile)
        {
            V u=V.Cross(axis,Abs(axis.y)>.94f?Z:Y).normalized,v=V.Cross(axis,u);
            V Pt(int k,int j){
                float a=2*PI*k/steps;
                return p+axis*profile[j]+(u*Cos(a)+v*Sin(a))*profile[j+1];
            }
            for(int i=0;i<steps;i++)for(int j=0;j<profile.Length-2;j+=2){
                V a=Pt(i,j),b=Pt(i+1,j),c=Pt(i+1,j+2),d=Pt(i,j+2);
                if(profile[j+1]<.0001f)Face(a,c,d,color);
                else if(profile[j+3]<.0001f)Face(a,b,c,color);
                else Face(a,b,c,color,d);
            }
        }
        public void Hoop(V p,V axis,float radius,float wire,Color color,int count=24){
            Turn(p,axis,color,count,-wire,radius,-wire*.5f,radius+wire,wire*.5f,radius+wire,wire,radius,wire*.5f,radius-wire,-wire*.5f,radius-wire,-wire,radius);
        }
        public void Arc(V p,V u,V v,float rad,float w,Color color,float start=0,float end=PI,int n=13){
            V At(float t)=>p+rad*(Cos(t)*u+Sin(t)*v);
            V last=At(start);
            for(int k=1;k<=n;k++){V next=At(Lerp(start,end,k/(float)n));Rod(last,next,w,w,color,5);last=next;}
        }
        public void Rock(V p,V scale,Color color,int segments=7)
        {
            V[] lower=new V[segments],mid=new V[segments],high=new V[segments];
            for(int j=0;j<segments;j++){
                V a=Rad((2*PI*j+R(-.26f,.26f))/segments);
                lower[j]=p+V.Scale(scale,a*R(.7f,.93f)-Y*.14f);
                mid[j]=p+V.Scale(scale,a*R(.83f,1.08f)+Y*R(.14f,.59f));
                high[j]=p+V.Scale(scale,a*R(.44f,.83f)+Y*R(.7f,1f));
            }
            for(int j=0;j<segments;j++){
                int k=(j+1)%segments;
                Face(lower[j],mid[j],mid[k],Marble(color*.74f),lower[k]);
                Face(mid[j],high[j],high[k],Marble(Var(color,.08f)),mid[k]);
                Face(p+Y*scale.y,high[k],high[j],Marble(color));
            }
        }
        public void Plant(V center,int n,float size)
        {
            for(int k=0;k<n;k++){
                V a=Rad(R(0,2*PI)),w=V.Cross(Y,a)*R(.045f,.105f)*size;
                V foot=center+a*R(0,.27f)*size;
                V mid=foot+(a*R(.06f,.28f)+Y*R(.11f,.28f))*size;
                V tip=mid+(a*R(.08f,.22f)+Y*R(-.06f,.31f))*size;
                Color c=Leaf(Var(leaf,.31f));
                Face(foot,mid-w,tip,c,mid+Y*.037f*size);Face(foot,mid+Y*.037f*size,tip,c,mid+w);
            }
        }
        public void Vine(V start,V across,V forward,float length)
        {
            V last=start;float phase=R(0,PI);
            int steps=CeilToInt(length/.104f);
            for(int k=1;k<=steps;k++){
                V p=start-Y*k*length/steps+across*(Sin(k*.46f+phase)*.075f+k*.006f);
                Rod(last,p,.009f,.008f,Wood(oak),4);
                V a=across*(k%2==0?1:-1);
                V m=p+a*R(.054f,.13f)+forward*R(.024f,.115f), tip=m+a*.052f-Y*R(.058f,.148f);
                Color c=Leaf(Var(leaf,.38f));
                Face(p,m+Y*.06f,tip,c,m+forward*.037f);Face(p,m+forward*.037f,tip,c,m-a*.051f-Y*.063f);
                last=p;
            }
        }
    }

    static void Backdrop()
    {
        var sky=GameObject.Find("MortalSkyline").transform;
        var forest=new Detail();
        int index=0;
        foreach(Transform group in sky){
            if(group.name=="SkylineGround"){Change(group.GetComponent<MeshRenderer>(),null);continue;}
            if(group.name.StartsWith("Conifer_")){
                var r=group.GetComponent<MeshRenderer>();V p=group.position;float h=r.bounds.size.y;
                Change(r,null);
                if(group.name.Contains("Court")) continue;
                Fir(forest,p,h);
                if(++index%9==0){forest.Commit("Copse"+index);forest=new Detail();}
                continue;
            }
            // Greybox.Prim used world positions under translated parents. Keep already local spires.
            foreach(Transform t in group){
                V q=t.position;
                if(Abs(q.x)>12||Abs(q.z)>12)continue;
                Q originalRotation=t.rotation;
                t.localPosition=q;t.localRotation=originalRotation;
                PrefabUtility.RecordPrefabInstancePropertyModifications(t);
            }
        }
        forest.Commit("CopseLast");
        var hills=new Detail();
        float Height(float x,float z){
            float d=Max(Abs(x)-56,Max(-z-32,z-327));
            return -.12f+SmoothStep(0,1,Clamp01(d/48))*(3+PerlinNoise(x*.031f+15,z*.036f+43)*15);
        }
        V Node(float x,float z)=>new V(x,Height(x,z),z);
        for(int x=-184;x<184;x+=8)for(int z=-120;z<454;z+=8){
            Color c=Leaf(Var(C(102,113,87),.12f));
            hills.Face(Node(x,z),Node(x,z+8),Node(x+8,z+8),c,Node(x+8,z));
        }
        for(int j=0;j<65;j++){
            float a=PI*j/64;
            Fir(hills,new V(Cos(a)*R(18,46),-.12f,-Sin(a)*R(17,34)-3),R(7,16));
        }
        hills.Commit("Hills");
        var edging=new Detail();
        foreach(int s in sides){
            for(int j=0;j<19;j++){
                V p=new V(s*R(12,21),-.12f,j*1.94f);
                Fir(edging,p,R(5,12));
                edging.Rock(p,new V(R(1,2.5f),R(.46f,1.68f),R(1.3f,3.8f)),slate);
            }
        }
        edging.Commit("CloisterGrove");
    }
    static void Fir(Detail d,V p,float h){
        d.Rod(p-Y*.17f,p+Y*h,h*.021f,.014f,Wood(dark,true),7);
        Color c=Var(pine,.22f);
        for(int k=0;k<9;k++){
            float f=k/9f;V center=p+Y*h*(.13f+.82f*f);
            for(int j=0;j<9;j++){
                V a=Rad(j*.69813f+k*2.35f),w=V.Cross(Y,a);
                float r=h*(.18f-f*.159f)*R(.76f,1.25f);
                V tip=center+a*r-Y*h*R(.015f,.075f);
                V high=center+Y*h*(.205f-f*.085f);
                V fold=V.Lerp(tip,high,.43f)+a*r*.19f;
                Color col=Leaf(Var(c*(.77f+.37f*f),.14f));
                d.Face(high,tip+w*r*.38f,tip,col,fold);
                d.Face(high,fold,tip,col,tip-w*r*.37f);
                d.Face(center,tip-w*r*.21f,tip+w*r*.25f,Leaf(c*.62f));
            }
        }
    }
    static void ArchGrille(Detail d,V p,V u,V n,float w,float h)
    {
        V At(float x,float y,float depth)=>p+u*x+Y*y+n*depth;
        float half=w*.5f;
        void Beam(V a,V b,float size,Color c)=>d.Rod(a,b,size,size,c,8);
        foreach(int s in sides){
            V foot=At(s*(half+.08f),0,.085f);
            d.Turn(foot,Y,Marble(ashlar),10,0,.24f,.13f,.24f,.22f,.17f,.31f,.15f,h-.2f,.15f,h-.1f,.2f,h,.21f,h,0);
            for(int i=0;i<3;i++)d.Hoop(foot+Y*(.31f+i*(h-.52f)*.5f),Y,.155f,.023f,Steel(gilt),12);
        }
        d.Arc(At(0,h,0),u,Y,half+.077f,.171f,Marble(limestone),0,PI,26);
        d.Arc(At(0,h,.14f),u,Y,half+.076f,.035f,Steel(gilt),0,PI,32);
        d.Arc(At(0,h,.012f),u,Y,half-.1f,.035f,Steel(iron),0,PI,26);
        int bars=RoundToInt(half/.175f);
        for(int j=-bars;j<=bars;j++){
            float x=j*half/(bars+.38f),top=h+Sqrt(Max(0,half*half-x*x))-.08f;
            Beam(At(x,0,0),At(x,top-.17f,0),.023f,Steel(iron));
            d.Rod(At(x,top-.17f,0),At(x,top-.116f,0),.014f,.056f,Steel(gilt),5);
            d.Rod(At(x,top-.116f,0),At(x,top,0),.056f,.002f,Steel(gilt),5);
            foreach(float y in new[]{.33f,1.12f,h-.2f}){
                d.Rod(At(x,y,.017f),At(x,y,.068f),.036f,.024f,Steel(gilt),7);
            }
        }
        foreach(float y in new[]{.33f,1.12f,h-.2f,h})Beam(At(-half,y,.027f),At(half,y,.027f),.038f,Steel(iron));
        V med=At(0,h-.6f,.086f);
        d.Hoop(med,n,.325f,.032f,Steel(gilt));
        for(int j=0;j<8;j++){
            float a=j*PI/4;
            V v=u*Cos(a)+Y*Sin(a);
            d.Rod(med,med+v*.314f,.071f,.007f,Steel(bronze),6);
        }
        for(int j=0;j<7;j++){
            float x=R(-half,half);
            d.Vine(At(x,h+Sqrt(Max(0,half*half-x*x))+.18f,.21f),u,n,R(.37f,1.31f));
        }
    }
    static void Boundaries()
    {
        var d=new Detail();
        // Five breaks in the abbey side walls, plus its open south end.
        foreach(var pair in new[]{new Vector2(-1,8.5f),new Vector2(-1,20),new Vector2(-1,29.5f),new Vector2(1,10.5f),new Vector2(1,29.5f)}){
            int s=(int)pair.x;float z=pair.y;float width=z==20?2:1;
            V p=new V(s*9.3f,0,z);
            Solid("Abbey / "+s+" / "+z,p+Y*2.1f,new V(.62f,4.2f,width+.085f));
            if(z==20){
                ArchGrille(d,p+X*.31f,Z,X,width,2.36f);
                d.Cut(p-X*.12f-Y*.105f,new V(6,.18f,4.28f),.045f,Marble(slate));
                d.Turn(p-X*2.74f,Y,Marble(limestone),8,0,.47f,.2f,.47f,.25f,.31f,.78f,.24f,.9f,.46f,1,.46f,1,.0f);
                d.Hoop(p-X*2.74f+Y*1.64f,X,.45f,.044f,Steel(gilt));
                d.Rod(p-X*2.74f+Y,p-X*2.74f+Y*2.33f,.081f,.056f,Marble(limestone));
                d.Rod(p-X*2.74f+Y*1.64f-Z*.59f,p-X*2.74f+Y*1.64f+Z*.59f,.067f,.067f,Marble(limestone));
            }else{
                for(int j=0;j<8;j++)d.Cut(p+Y*(.2f+j*.4f),new V(.61f,.394f,width+.02f),.036f,Marble(Var(ashlar)));
                d.Cut(p+Y*3.25f,new V(.77f,.18f,1.23f),.035f,Marble(limestone));
                for(int k=0;k<5;k++)d.Vine(p-X*s*.4f+Y*3.28f+Z*R(-.42f,.42f),Z,-s*X,R(.4f,1.47f));
            }
            for(int k=0;k<10;k++){
                V q=p-X*s*R(.34f,.78f)+Z*R(-1.26f,1.26f);d.Plant(q,12,R(.58f,1.24f));
                if(k%2==0)d.Rock(q,new V(.19f,.17f,.23f),ashlar);
            }
        }
        Solid("Abbey / South",new V(0,3,-.25f),new V(6.14f,6,.5f));
        ArchGrille(d,new V(0,0,-.045f),X,Z,6,3.66f);
        for(int j=0;j<17;j++){
            V p=new V(R(-9,9),0,R(-8,-2));d.Rock(p,new V(.91f,R(.5f,1.44f),.75f),slate);d.Plant(p,21,2.5f);
        }
        // Real footing and lintels at the ends of the cathedral approach.
        foreach(int s in sides){
            V p=new V(s*7.28f,0,216.94f);
            Solid("Porch pier "+s,p+Y*2,new V(.72f,4,1.24f));
            for(int k=0;k<10;k++)d.Cut(p+Y*(.195f+.4f*k),new V(.83f,.393f,1.18f),.033f,Marble(Var(limestone)));
            d.Cut(p+Y*4,new V(1,.24f,1.34f),.05f,Marble(slate));
            d.Turn(p+Y*4.11f,Y,Marble(limestone),8,0,.37f,.26f,.36f,.42f,.24f,1.55f,.01f);
            foreach(float x in new[]{40.23f,139.76f}){
                Solid("Street seam "+s+" "+x,new V(4.29f*s,2.45f,x),new V(.49f,4.9f,.57f));
                d.Cut(new V(4.29f*s,2.45f,x),new V(.56f,4.92f,.59f),.05f,Marble(ashlar));
            }
        }
        d.Commit("AbbeyBoundary");
    }

    static void RaggedTree(Detail d,V p,float h,int depth){
        Color bark=C(87,65,48);
        void Twig(V a,V dir,float length,float width,int level){
            V n=dir.normalized,side=Rad(R(0,6.28f));
            V b=a+n*length*.46f+side*(length*.083f),tip=a+n*length;
            d.Rod(a-n*width*.26f,b,width,width*.77f,Wood(Var(bark),true),level>1?9:5);
            d.Rod(b-n*width*.21f,tip,width*.82f,width*(level==0?.09f:.48f),Wood(bark,true),level>1?9:5);
            if(level<=0)return;
            Twig(tip,n+side*.41f+Y*.24f,length*.74f,width*.53f,level-1);
            Twig(tip,n*.57f-side*.82f+Y*.32f,length*R(.47f,.81f),width*.44f,level-1);
            if(level>1)Twig(b,V.Cross(side,Y)*.87f+n*.36f+Y*.48f,length*.62f,width*.38f,level-1);
        }
        V last=p;
        for(int i=0;i<7;i++){
            V q=p+Y*h*(i+1)/7+Rad(i*1.1f)*.16f;
            float radius=.265f-.031f*i;
            d.Rod(last-Y*.086f,q,radius,radius-.019f,Wood(bark,true),12);
            if(i>=2)Twig(q-Y*.13f,Rad(i*2.39f)+Y*R(.35f,1.08f),1.23f-i*.068f,radius*.61f,depth);
            last=q;
        }
        for(int i=0;i<9;i++){
            V n=Rad(i*.698f);V q=p+n*.48f+Y*.093f;
            d.Rod(p+Y*.58f,q,.145f,.086f,Wood(bark,true));
            d.Rod(q,p+n*R(.81f,1.27f)-Y*.04f,.092f,.021f,Wood(bark));
            d.Plant(p+n*R(.34f,.78f),8,.73f);
        }
        Contact(p,1.11f,1.13f);
    }
    static void Courtyard()
    {
        var d=new Detail();
        foreach(int s in sides){
            for(int j=0;j<13;j++){
                V a=new V(s*(4.42f+.847f*j),0,144.07f);
                d.Cut(a+Y*.18f,new V(.834f,.36f,.42f),.031f,Marble(Var(ashlar)));
                d.Cut(a+Y*6.076f-Z*.34f,new V(.857f,.205f,.93f),.03f,Marble(Var(limestone)));
                d.Cut(a+Y*5.79f-Z*.11f,new V(.85f,.123f,.28f),.017f,Marble(slate));
                d.Plant(a+Z*.22f,12,R(.62f,1.4f));
            }
            foreach(float x in new[]{4.42f,7.05f,11.86f,14.4f}){
                V p=new V(x*s,0,144.16f);
                for(int k=0;k<12;k++)d.Cut(p+Y*(.25f+k*.5f),new V(.67f,.488f,.81f),.045f,Marble(Var(ashlar,.095f)));
                d.Cut(p+Y*.24f,new V(.95f,.48f,1.06f),.057f,Marble(slate));
                d.Cut(p+Y*5.63f,new V(.86f,.21f,1.04f),.042f,Marble(limestone));
                d.Cut(p+Y*6.18f,new V(.92f,.23f,1.12f),.044f,Marble(slate));
                Contact(p,.82f,.91f);
            }
            // Memorial blind arcade against the pyre court, no route through this wall.
            V c=new V(s*9.44f,0,144.08f);
            d.Arc(c+Y*3.13f,X,Y,1.87f,.194f,Marble(limestone),0,PI,29);
            d.Arc(c+Y*3.13f+Z*.073f,X,Y,1.61f,.07f,Marble(slate),0,PI,26);
            foreach(int k in sides){
                V foot=c+X*k*1.87f;
                d.Turn(foot,Y,Marble(ashlar),12,0,.33f,.43f,.33f,.57f,.21f,2.88f,.18f,3.06f,.3f,3.19f,.3f,3.19f,0);
                d.Hoop(foot+Y*2.84f,Y,.197f,.035f,Steel(gilt));
            }
            V crest=c+Y*3.32f+Z*.18f;
            d.Hoop(crest,Z,.82f,.064f,Marble(limestone),32);d.Hoop(crest,Z,.725f,.02f,Steel(gilt),32);
            for(int i=0;i<12;i++){
                V a=Wheel(PI*i/6),b=Wheel(PI*(i+1)/6);
                V axis=(a+b).normalized;
                V tip=crest+axis*(i%2==0?.688f:.49f);
                V l=crest+a*.274f,r=crest+b*.274f;
                d.Face(crest+Z*.13f,l,tip,Steel(bronze));d.Face(crest+Z*.13f,tip,r,Steel(gilt));
                d.Rod(crest+a*.716f,crest+a*.716f+Z*.071f,.031f,.019f,Steel(iron));
            }
            d.Turn(crest,Z,Steel(iron),16,.058f,.23f,.192f,.193f,.2f,0);d.Hoop(crest+Z*.198f,Z,.152f,.019f,Steel(gilt));
            d.Cut(c+Y*.245f+Z*.34f,new V(2.62f,.34f,.526f),.034f,Marble(slate));
            for(int k=0;k<12;k++)d.Vine(c+Y*6.21f+Z*.19f+X*R(-2.39f,2.39f),X,Z,R(.48f,2.16f));
            for(int i=0;i<7;i++){
                V q=c+X*(i-3)*.33f+Z*.42f;
                float h=R(.51f,.82f);
                d.Turn(q,Y,Marble(cream),9,.36f,.052f,h,.049f,h,.0f);
                d.Rod(q+Y*h,q+Y*(h+.082f),.036f,.001f,Finish(C(255,154,54),.65f));
            }
        }
        d.Commit("Remembrance");
        foreach(var r in original.Where(r=>r.name=="Grove0"||r.name=="Grove1"||r.name=="Grove2")){
            Change(r,null);
            var tree=new Detail();
            V p=r.name=="Grove2"?new V(-11.75f,0,149.5f):r.name=="Grove0"?new V(-6.75f,0,14):new V(-5.89f,0,89.71f);
            RaggedTree(tree,p,R(5,6.15f),3);
            tree.Commit("Ash"+r.name);
        }
        foreach(var r in original.Where(r=>r.name=="Grove12"||r.name=="Grove13"||r.name=="Grove3"||r.name=="Grove4")){
            V offset=r.name=="Grove12"?new V(-1.3f,0,1.87f):r.name=="Grove13"?new V(1,0,-1.47f):r.name=="Grove3"?new V(.48f,0,-1.32f):new V(-.28f,0,-.476f);
            r.transform.position+=offset;
        }
    }

    static void Sack(Detail d,V p,float scale,Color color){
        int n=16;
        float[] radii={.142f,.232f,.25f,.19f,.057f,.049f,.103f};
        float[] heights={0,.095f,.27f,.407f,.52f,.555f,.623f};
        V Point(int i,int k){
            float a=2*PI*i/n,t=heights[k];
            float r=radii[k]*(1+Sin(5*a+2*t)*(.055f+t*.17f));
            return p+scale*new V(r*Cos(a)+.21f*t*t,t+.065f*t*Sin(3*a),.86f*r*Sin(a));
        }
        for(int j=0;j<n;j++){
            for(int k=0;k<6;k++)d.Face(Point(j,k),Point(j+1,k),Point(j+1,k+1),Cloth(Var(color,.061f)),Point(j,k+1));
            d.Face(Point(j,6),Point(j+1,6),p+Y*scale*.566f,Cloth(dark));
        }
        for(int j=0;j<3;j++)d.Hoop(p+(X*.061f+Y*(.523f+.015f*j))*scale,Y,.061f*scale,.01f*scale,Wood(sepia),13);
    }
    static void Cask(Detail d,V p,float r,float h,bool open=false)
    {
        int count=open?14:20;
        if(!open)Solid("Cooperage",p+Y*h*.5f,new V(1.63f*r,h,1.63f*r));
        float[] levels={0,.045f,.24f,.5f,.77f,.945f,1};
        float Radius(float t)=>r*(.856f+.144f*Sin(PI*t));
        for(int j=0;j<count;j++){
            float a=(j+.028f)*PI*2/count,b=(j+.972f)*PI*2/count;
            Color wood=Wood(Var(sepia,.22f),true);
            V Node(float q,float t,float inset=0)=>p+Y*(h*t)+Rad(q)*(Radius(t)-inset);
            for(int k=0;k<levels.Length-1;k++){
                float low=levels[k],high=levels[k+1];
                d.Face(Node(a,low),Node(a,high),Node(b,high),wood,Node(b,low));
                d.Face(Node(b,low),Node(b,high),Node(b,high,.017f),Wood(dark,true),Node(b,low,.017f));
            }
            d.Face(Node(a,1),Node(b,1),Node(b,1,.026f),Wood(Var(bone)),Node(a,1,.026f));
            d.Face(Node(a,1,.026f),Node(b,1,.026f),Node(b,.57f,.032f),Wood(dark,true),Node(a,.57f,.032f));
            if(!open&&j%3==0)foreach(float t in new[]{.12f,.88f}){
                V q=Node((a+b)*.5f,t);d.Rod(q,q+Rad((a+b)*.5f)*.027f,.017f,.012f,Steel(gilt),7);
            }
        }
        foreach(float t in new[]{.117f,.295f,.725f,.882f}){
            float w=.027f*h,u=t-w/h,v=t+w/h;
            d.Turn(p,Y,Steel(iron),count,u*h,Radius(u)-.008f,u*h,Radius(u)+.011f,v*h,Radius(v)+.011f,v*h,Radius(v)-.008f);
        }
        if(!open){
            float step=r*1.61f/7;
            for(int j=-3;j<=3;j++){
                float x=j*step,z=Sqrt(Max(.001f,Pow(r*.806f,2)-x*x));
                d.Cut(p+Y*(h-.034f)+X*x,new V(step-.004f,.024f,z*2),.004f,Wood(Var(sepia),true));
            }
            d.Turn(p+X*r*.37f+Y*(h-.024f),Y,Wood(bone),9,0,.036f,.018f,.032f,.018f,0);
        }
        Contact(p,r*1.35f,r*1.35f);
    }
    static void Crate(Detail d,V p,float w){
        for(int i=-2;i<=2;i++){
            d.Cut(p+Y*w*.783f+X*w*i*.185f,new V(.176f,.053f,.89f)*w,.006f,Wood(Var(oak),true));
            foreach(int s in sides){
                d.Cut(p+Y*w*.4f+X*w*s*.445f+Z*w*i*.18f,new V(.055f,.71f,.17f)*w,.007f,Wood(Var(sepia),true));
                d.Cut(p+Y*w*.4f+Z*w*s*.446f+X*w*i*.18f,new V(.172f,.71f,.046f)*w,.007f,Wood(Var(sepia),true));
            }
        }
        foreach(int s in sides){
            foreach(float y in new[]{.073f,.734f}){
                d.Cut(p+Y*w*y+X*w*.486f*s,new V(.088f,.112f,1.02f)*w,.011f,Wood(oak));
                d.Cut(p+Y*w*y+Z*w*.48f*s,new V(.98f,.112f,.09f)*w,.011f,Wood(oak));
                foreach(int t in sides){
                    V q=p+X*w*.52f*s+Z*w*.416f*t+Y*y*w;
                    d.Rod(q,q+X*s*.025f,.021f,.014f,Steel(iron),7);
                }
            }
            d.Cut(p+X*s*w*.494f+Y*.4f*w,new V(.074f,.092f,.985f)*w,.012f,Wood(oak),Q.Euler(s*32,0,0));
            foreach(int t in sides)d.Cut(p+X*s*w*.47f+Z*t*w*.447f+Y*w*.39f,new V(.091f,.74f,.098f)*w,.012f,Wood(sepia,true));
        }
        Contact(p,.89f*w,.79f*w);
    }
    static void Handcart(Detail d,V p){
        Solid("Wagon",p+Y*.536f,new V(1.11f,1.055f,1.72f));
        V axle=p+Y*.477f;
        d.Rod(axle-X*.774f,axle+X*.774f,.067f,.067f,Steel(iron),12);
        for(int i=-3;i<=3;i++)d.Cut(p+X*.14f*i+Y*.647f,new V(.138f,.091f,1.77f),.012f,Wood(Var(oak),true));
        foreach(int s in sides){
            V hub=axle+X*s*.602f;
            d.Turn(hub,X,Wood(oak),32,-.051f,.393f,-.062f,.443f,-.044f,.462f,.045f,.462f,.064f,.444f,.055f,.39f,-.051f,.393f);
            d.Turn(hub,X,Steel(iron),32,-.068f,.449f,-.055f,.473f,.055f,.473f,.068f,.449f);
            d.Turn(hub,X*s,Wood(sepia),12,-.11f,.075f,-.046f,.115f,.093f,.116f,.116f,.081f,.116f,.0f);
            d.Hoop(hub+X*s*.079f,X,.113f,.018f,Steel(gilt),14);
            d.Rod(hub+X*s*.117f,hub+X*s*.175f,.066f,.047f,Steel(iron),8);
            for(int j=0;j<12;j++){
                float a=j*PI/6;V v=Y*Sin(a)+Z*Cos(a);
                d.Rod(hub+v*.083f,hub+v*.421f,.038f,.021f,Wood(Var(sepia)),7);
                d.Rod(hub+v*.427f+X*.052f*s,hub+v*.427f+X*.073f*s,.015f,.012f,Steel(gilt),6);
            }
            foreach(int k in sides){
                d.Cut(p+X*s*.466f+Z*k*.822f+Y*.858f,new V(.093f,.71f,.102f),.012f,Wood(oak,true));
                for(int j=0;j<3;j++){
                    V n=p+X*s*.5f+Z*k*.816f+Y*(.773f+.138f*j);
                    d.Rod(n,n+X*s*.032f,.018f,.014f,Steel(iron));
                }
            }
            for(int j=0;j<3;j++){
                d.Cut(p+X*s*.443f+Y*(.773f+.138f*j),new V(.066f,.125f,1.76f),.011f,Wood(Var(sepia)));
                if(s>0)d.Cut(p+Z*.851f+Y*(.773f+.138f*j),new V(.87f,.125f,.066f),.011f,Wood(Var(sepia)));
            }
            V foot=p+X*.345f*s+Z*.47f+Y*.57f,handle=p+X*.4f*s-Z*1.99f+Y*.348f;
            d.Rod(foot,handle,.064f,.041f,Wood(oak),9);
            d.Rod(handle,handle-Z*.206f,.046f,.038f,Wood(sepia),10);
            d.Rod(p+X*.344f*s-Y*.004f-Z*.771f,p+X*.361f*s+Y*.59f-Z*.685f,.047f,.039f,Wood(oak,true));
            Contact(hub,.17f,.27f);
        }
        Sack(d,p+Y*.69f+Z*.48f,1.31f,bone);Sack(d,p+Y*.7f-X*.201f-Z*.24f,1.12f,C(160,137,99));
        Sack(d,p+Y*.68f+X*.18f-Z*.15f,.93f,bone);
        Contact(p,.85f,1.36f);
    }

    static void Lantern(Detail d,V p,V u)
    {
        Color black=Steel(iron),brass=Steel(gilt);
        d.Turn(p,Y,Marble(ashlar),8,0,.291f,.11f,.29f,.16f,.239f,.4f,.211f,.46f,.156f,.47f,0);
        d.Turn(p,Y,black,10,.4f,.15f,.53f,.148f,.62f,.098f,.84f,.068f,1.67f,.06f,1.82f,.047f,3.28f,.047f,3.38f,.093f,3.6f,.0f);
        foreach(float y in new[]{.463f,.551f,.729f,1.65f,3.14f,3.31f})
            d.Hoop(p+Y*y,Y,y<.56f?.152f:y<.8f?.082f:.062f,.013f,brass,12);
        V arm=p+Y*3.23f;
        d.Rod(arm-u*.125f,arm+u*.749f,.038f,.032f,black,8);
        d.Arc(arm+u*.248f-Y*.273f,u,Y,.242f,.023f,black,-PI*.89f,PI*.95f,21);
        d.Rod(arm+u*.456f-Y*.151f,arm+u*.575f,.022f,.021f,black);
        V hub=p+u*.645f+Y*2.445f;
        d.Hoop(hub+Y*.675f,V.Cross(u,Y),.094f,.016f,black,13);
        d.Turn(hub,Y,black,8,-.165f,.001f,-.044f,.122f,0,.196f,.035f,.199f,.043f,0);
        d.Turn(hub,Y,Finish(C(255,176,77),.65f),8,.036f,.152f,.423f,.204f);
        d.Turn(hub,Y,black,8,.411f,.24f,.45f,.243f,.493f,.177f,.578f,.056f,.631f,.042f,.634f,0);
        for(int j=0;j<8;j++){
            V a=Rad(j*PI/4);
            d.Rod(hub+a*.165f,hub+Y*.447f+a*.219f,.015f,.016f,black,5);
            d.Rod(hub+a*.22f+Y*.45f,hub+Y*.607f,.011f,.006f,brass,4);
        }
        foreach(float h in new[]{.038f,.418f,.58f})d.Hoop(hub+Y*h,Y,h<.1f?.178f:h>.5f?.062f:.223f,.011f,brass,12);
        Contact(p,.415f,.415f);
    }
    static void DrawWell(Detail d,V p)
    {
        Solid("Well kerb",p+Y*.51f,new V(1.74f,1.016f,1.74f));
        for(int k=0;k<5;k++)for(int j=0;j<16;j++){
            float a=PI*(j+k*.5f)/8;
            float radius=k==4?.905f:.865f;
            V mid=p+Rad(a)*radius+Y*(.109f+k*.207f);
            d.Cut(mid,new V(k==4?.323f:.26f,.202f,k==4?.393f:.364f),.029f,Marble(Var(ashlar)),Q.Euler(0,-a*Rad2Deg,0));
        }
        d.Turn(p,Y,Steel(C(40,67,66)),24,.674f,.79f,.684f,0);
        foreach(int s in sides){
            V foot=p+Z*.893f*s+Y*.97f;
            d.Cut(foot+Y*.92f,new V(.185f,1.91f,.188f),.023f,Wood(oak,true));
            for(int j=0;j<3;j++)
                d.Cut(foot+Y*(.235f+.69f*j),new V(.204f,.071f,.207f),.011f,Steel(iron));
            foreach(int k in sides)d.Rod(foot+Y*1.14f,foot+Y*1.68f+X*k*.69f,.059f,.061f,Wood(sepia));
            d.Cut(p+Y*2.65f+Z*s*.89f,new V(2.29f,.119f,.15f),.014f,Wood(oak));
            d.Rod(p+Y*2.613f+Z*s*.89f,p+Y*3.3f+Z*s*.89f,.074f,.062f,Wood(oak,true));
            for(int row=0;row<5;row++)for(int j=-4;j<=4;j++){
                float x=(.145f+row*.239f)*s;
                d.Cut(p+X*x+Z*(j*.276f+row%2*.043f)+Y*(3.28f-Abs(x)*.555f),
                  new V(.352f,.064f,.274f),.009f,Marble(Var(C(77,83,91))),Q.Euler(0,0,-s*27));
            }
        }
        d.Rod(p+Y*3.32f+Z*1.3f,p+Y*3.32f-Z*1.3f,.11f,.11f,Wood(oak),9);
        V spindle=p+Y*2.24f;d.Rod(spindle-Z*1.14f,spindle+Z*1.03f,.079f,.079f,Wood(sepia),11);
        for(int j=-6;j<=6;j++)d.Hoop(spindle+Z*j*.03f,Z,.09f,.016f,Cloth(bone),12);
        d.Rod(spindle-Z*1.13f,spindle-Z*1.13f+X*.24f-Y*.194f,.032f,.029f,Steel(iron));
        d.Rod(spindle-Z*1.13f+X*.24f-Y*.194f,spindle-Z*1.41f+X*.24f-Y*.194f,.044f,.033f,Wood(oak));
        V bucket=p+Y*1.093f+X*.084f;
        d.Rod(spindle+X*.084f,bucket+Y*.78f,.016f,.016f,Cloth(bone));
        Cask(d,bucket,.248f,.427f,true);d.Arc(bucket+Y*.36f,Z,Y*1.9f,.223f,.014f,Steel(iron));
        d.Turn(p,Y,Marble(C(96,93,85)),32,0,.853f,1.021f,.853f,1.021f,.762f,.68f,.762f);
        for(int j=0;j<12;j++)d.Plant(p+Rad(R(0,2*PI))*1.07f,12,.64f);
        Contact(p,1.53f,1.53f);
    }
    static void Booth(Detail d,V p,bool red){
        Solid("Stall",p+Y*.47f,new V(2.07f,.93f,1.018f));
        Color tint=red?russet:C(58,100,98);
        foreach(int s in sides){
            foreach(int t in sides){
                V foot=p+X*s*1.05f+Z*t*.565f;
                d.Turn(foot,Y,Wood(sepia,true),8,0,.077f,.15f,.068f,2.38f,.049f,2.54f,.089f,2.71f,0);
                d.Hoop(foot+Y*2.32f,Y,.077f,.015f,Steel(gilt),10);
                d.Rod(foot+Y*1.93f,foot+Y*2.424f-X*s*.48f,.039f,.039f,Wood(oak));
            }
            d.Cut(p+Y*2.444f+Z*s*.572f,new V(2.55f,.08f,.082f),.012f,Wood(oak));
            d.Cut(p+X*s*.994f+Y*.424f,new V(.06f,.854f,.943f),.012f,Wood(oak,true));
            for(int j=-6;j<=6;j++)d.Cut(p+X*j*.155f+Y*.446f+Z*s*.455f,new V(.15f,.849f,.049f),.008f,Wood(Var(oak),true));
            for(int j=0;j<2;j++)d.Cut(p+Y*(.18f+.574f*j)+Z*s*.498f,new V(2.094f,.082f,.063f),.009f,Wood(sepia));
        }
        for(int k=-2;k<=2;k++)d.Cut(p+Y*.879f+Z*k*.224f,new V(2.232f,.08f,.22f),.011f,Wood(Var(sepia)));
        // Separate fabric gores follow a sagging ridge and a scalloped edge.
        V Fabric(float u,float v)=>p+X*(u-.5f)*2.65f+Z*.95f*v+Y*(2.977f-.64f*Abs(v)-.163f*Sin(Abs(v)*PI)+.028f*Cos(u*PI*22)-.053f*Sin(PI*u));
        for(int i=0;i<66;i++){
            float a=i/66f,b=(i+1)/66f;
            Color c=Cloth(i/6%2==0?tint:cream);
            for(int j=-7;j<7;j++){
                float t=j/7f,k=(j+1)/7f;
                d.Face(Fabric(a,t),Fabric(b,t),Fabric(b,k),c,Fabric(a,k));
            }
            foreach(int s in sides){
                V Hem(float x)=>Fabric(x,s)-Y*(.137f+.119f*Abs(Sin(x*11*PI)))+Z*s*.048f;
                d.Face(Fabric(a,s),Fabric(b,s),Hem(b),c,Hem(a));
                d.Rod(Hem(a),Hem(b),.009f,.009f,Cloth(bronze),4);
            }
        }
        for(int k=-1;k<=1;k++){
            V tray=p+X*k*.664f+Y*.921f;
            d.Turn(tray,Y,Wood(sepia),14,0,.223f,.187f,.289f,.195f,.26f,.032f,.205f);
            for(int j=0;j<5;j++) d.Hoop(tray+Y*(.046f+j*.033f),Y,.239f+j*.012f,.012f,Wood(Var(bone)),14);
            Color fruit=k==1?C(176,53,33):k==0?C(171,149,58):C(109,131,55);
            for(int j=0;j<14;j++){
                V a=tray+Rad(j*2.4f)*(.23f*Sqrt(j/14f))+Y*(.279f-j*.007f);
                d.Turn(a,Y,Marble(Var(fruit)),7,-.06f,0,-.035f,.057f,.023f,.069f,.06f,.04f,.05f,0);
                d.Rod(a+Y*.05f,a+Y*.087f+X*.012f,.006f,.003f,Wood(dark),4);
            }
        }
        for(int k=0;k<5;k++){
            V hook=p+X*(.93f-.178f*k)+Z*.558f+Y*2.46f;
            V end=hook-Y*R(.31f,.57f);d.Rod(hook,end,.008f,.009f,Wood(oak,true));
            for(int j=0;j<9;j++){
                V q=end+Rad(j*2.4f)*R(.015f,.066f)-Y*j*.021f;
                d.Rod(q,q-Y*.122f,.037f,.002f,Leaf(Var(red?russet:leaf)),6);
            }
        }
        Contact(p,1.69f,.954f);
    }
    static void Road()
    {
        foreach(var f in original.Where(r=>r.name.StartsWith("Trade")&&r.transform.parent.name=="Mortal • First Light")){
            // Preserve all upper-storey joinery. The lower freestanding fittings are replaced below.
            var mf=f.GetComponent<MeshFilter>();var m=Object.Instantiate(mf.sharedMesh);
            var vertices=m.vertices;int[] t=m.triangles;var kept=new List<int>();
            for(int j=0;j<t.Length;j+=3){
                if(Max(vertices[t[j]].y,Max(vertices[t[j+1]].y,vertices[t[j+2]].y))<1.102f)continue;
                kept.Add(t[j]);kept.Add(t[j+1]);kept.Add(t[j+2]);
            }
            if(kept.Count==0){Change(f,null);Object.DestroyImmediate(m);}
            else if(kept.Count<t.Length){m.SetTriangles(kept,0);mf.sharedMesh=Save(m,"V2_"+f.name+".asset");}
            else Object.DestroyImmediate(m);
        }
        var groups=original.Where(r=>r.transform.parent!=null).GroupBy(r=>r.transform.parent)
            .OrderBy(g=>g.Key.name).ThenBy(g=>g.Key.position.z).ThenBy(g=>g.Key.position.x);
        var bins=new Dictionary<int,Detail>();
        foreach(var g in groups){
            string label=g.Key.name;
            bool cart=label.StartsWith("Prop_HandCart"),lamp=label.StartsWith("StreetLamp_"),barrel=label.StartsWith("Prop_MortalBarrels"),
                stack=label.StartsWith("Prop_FirewoodStack"),rock=label.StartsWith("Prop_MortalRubble"),stall=label.StartsWith("Prop_Stall_");
            if(!(cart||lamp||barrel||stack||rock||stall||label=="Prop_Well"||label=="Pew_Cathedral"||label=="Prop_Statue_BrokenSaint"))continue;
            V p=g.Key.position;p.y=0;
            int k=FloorToInt(p.z/13);
            if(!bins.TryGetValue(k,out var d))bins.Add(k,d=new Detail());
            foreach(var r in g) Change(r,null);
            float s=Sign(p.x);
            if(lamp)Lantern(d,p,-s*X);
            else if(cart){
                p.x-=s*.427f;
                if(label.EndsWith("_M12")){p.z+=1.64f;p.x-=.72f;}
                if(label.EndsWith("_M4"))p.z-=1.54f;
                if(label.EndsWith("_M8"))p.z-=.43f;
                Handcart(d,p);
            }else if(stack){
                if(label.EndsWith("_M7"))p.z-=1.87f;
                if(label.EndsWith("_M13"))p.z+=.49f;
                p.x-=s*.105f;
                for(int row=0;row<3;row++)for(int j=0;j<6-row;j++){
                    V a=p+Y*(.128f+row*.214f)+Z*((j-(5-row)*.5f)*.233f);
                    V front=a-X*s*R(.43f,.57f),back=a+X*s*.42f;
                    float radius=R(.099f,.125f);
                    d.Rod(back,front,radius,radius*.98f,Wood(Var(oak)),10);
                    d.Rod(front,front-X*s*.007f,radius*.83f,radius*.85f,Wood(Var(bone)),11);
                    for(int i=0;i<2;i++)d.Hoop(front-X*s*.008f,X,radius*(.33f+i*.29f),.003f,Wood(sepia),10);
                    d.Rod(front-X*s*.012f+Z*.014f,front-X*s*.012f+Y*.086f,.006f,.002f,Wood(dark),4);
                }
                foreach(int j in sides)d.Rod(p+Z*j*.69f,p+Z*j*.83f+Y*.77f,.049f,.035f,Wood(oak,true));
                Contact(p,.86f,1.14f);
            }else if(barrel){
                if(label.EndsWith("_M5"))p.z+=2.53f;
                if(label.EndsWith("_M11")){p.z-=.53f;p.x+=.056f;}
                p.x-=s*.097f;
                Cask(d,p,.371f,1.04f);Cask(d,p-X*s*.216f+Z*s*.795f,.328f,.86f);
                Crate(d,p-X*s*.29f-Z*s*.871f,.794f);
                Sack(d,p-X*s*.677f-Z*s*.133f,1.08f,bone);
            }else if(rock){
                if(label.EndsWith("_0"))p.z-=.53f;
                if(label.EndsWith("_2"))p.z+=1.19f;
                if(label.EndsWith("_10"))p.z+=1.67f;
                p.x-=s*.14f;
                for(int j=0;j<32;j++){
                    float a=R(0,2*PI),h=R(.069f,.348f),dist=R(.0f,1.18f);
                    V q=p+new V(Cos(a)*.487f,0,Sin(a))*dist;
                    d.Rock(q,new V(h*.83f,h*(1.28f-dist*.75f),h*R(.77f,1.49f)),Var(ashlar,.29f),6);
                }
                for(int i=0;i<6;i++)d.Plant(p+Rad(R(0,6.28f))*.51f,8,.68f);
                Contact(p,.98f,1.36f);
            }else if(stall)Booth(d,p,label.EndsWith("Red"));
            else if(label=="Prop_Well")DrawWell(d,p);
            else if(label=="Pew_Cathedral")Pew(d,p);
            else Statue(d,p);
        }
        foreach(var bin in bins)bin.Value.Commit("Lane"+bin.Key);
    }

    static void Pew(Detail d,V p)
    {
        Color timber=Wood(C(104,63,41));
        for(int j=0;j<4;j++)d.Cut(p+Y*.456f+Z*(j-1.5f)*.16f,new V(3.54f,.115f,.157f),.016f,timber);
        for(int j=-7;j<=7;j++){
            d.Cut(p+X*j*.225f+Y*.915f-Z*.343f,new V(.218f,.85f,.081f),.009f,Wood(Var(sepia),true),Q.Euler(-6,0,0));
            V c=p+X*j*.225f+Y*1.225f-Z*.429f;
            d.Rod(c,c-Z*.019f,.017f,.012f,Steel(gilt),7);
        }
        foreach(float y in new[]{.535f,1.298f})d.Cut(p+Y*y-Z*(.281f+y*.102f),new V(3.55f,.109f,.118f),.023f,timber);
        d.Rod(p+Y*1.368f-Z*.412f-X*1.83f,p+Y*1.368f-Z*.412f+X*1.83f,.055f,.055f,Wood(sepia),10);
        d.Cut(p+Y*.146f+Z*.46f,new V(3.52f,.13f,.238f),.023f,Cloth(wine));
        foreach(int s in sides){
            V end=p+X*s*1.726f;
            foreach(float z in new[]{-.34f,.286f}){
                V foot=end+Z*z;float h=z<0?1.38f:.776f;
                d.Turn(foot,Y,timber,10,0,.104f,.155f,.104f,.204f,.062f,h-.11f,.058f,h-.055f,.092f,h,.072f,h+.124f,.033f,h+.218f,0);
                d.Hoop(foot+Y*(h-.078f),Y,.085f,.014f,Steel(gilt),10);
                Contact(foot,.189f,.186f);
            }
            d.Cut(end+Y*.287f,new V(.093f,.184f,.788f),.019f,timber);
            d.Rod(end+Y*.786f+Z*.312f,end+Y*1.051f-Z*.367f,.069f,.073f,Wood(oak),9);
            d.Hoop(end+Y*.689f,X,.167f,.034f,Wood(oak),16);
            d.Rod(end+Y*.524f,end+Y*.842f,.019f,.019f,Steel(gilt));
        }
    }
    static void Statue(Detail d,V p)
    {
        var stone=Marble(C(202,194,176));
        d.Turn(p,Y,Marble(ashlar),8,0,.91f,.17f,.91f,.22f,.831f,.28f,.83f,.42f,.687f,.937f,.667f,1.014f,.78f,1.1f,.795f,1.2f,.7f,1.2f,0);
        foreach(float y in new[]{.29f,1.044f})d.Hoop(p+Y*y,Y,.802f,.027f,Steel(gilt),8);
        V At(int i,int j){
            float a=i*PI/24,t=j/12f,h=1.2f+1.564f*t;
            float w=.476f-.275f*t+.134f*Exp(-Pow((t-.856f)*11,2))+.053f*Sin(12*a+t*3.4f)*(1.2f-t);
            return p+Y*h+new V(w*.81f*Cos(a)-.11f*t,0,w*Sin(a));
        }
        for(int j=0;j<12;j++)for(int i=0;i<48;i++)d.Face(At(i,j),At(i,j+1),At(i+1,j+1),stone,At(i+1,j));
        foreach(int s in sides){
            V a=p-X*.1f+Y*2.507f+Z*s*.292f,b=p-X*.215f+Y*2.15f+Z*s*.385f;
            d.Rod(a,b,.137f,.124f,stone,10);
            d.Rod(b,p-X*.493f+Y*2.374f+Z*s*.09f,.133f,.071f,stone,9);
            d.Rod(p-X*.473f+Y*2.35f+Z*s*.09f,p-X*.515f+Y*2.556f+Z*s*.027f,.073f,.034f,stone);
            for(int j=0;j<6;j++){
                V baseWing=p+Y*2.34f+X*.07f+Z*s*.21f;
                V tip=baseWing+Z*s*(.37f+.075f*j)+X*.284f+Y*((s>0?1.19f:.76f)-j*.149f);
                V mid=V.Lerp(baseWing,tip,.61f)+Z*s*.09f;
                d.Rod(baseWing,mid,.13f,.102f,stone,7);d.Rod(mid,tip,.105f,.006f,stone,7);
            }
        }
        d.Turn(p-X*.13f+Y*2.68f,(-X*.17f+Y).normalized,stone,14,-.045f,.149f,.068f,.184f,.252f,.192f,.345f,.115f,.372f,0);
        V halo=p+Y*2.934f+X*.105f;
        d.Hoop(halo,X,.467f,.031f,Steel(gilt),32);
        for(int j=0;j<17;j++){
            V u=Y*Sin(j*PI/16)+Z*Cos(j*PI/16);
            d.Rod(halo+u*.44f,halo+u*(j%2==0?.619f:.545f),.036f,.002f,Steel(gilt),6);
        }
        for(int k=0;k<8;k++)d.Plant(p+Rad(k*.784f)*.89f,10,.63f);
        Contact(p,1.34f,1.37f);
    }


    static void Fixtures()
    {
        var street=new Detail();var chapel=new Detail();var archive=new Detail();var yard=new Detail();
        foreach(var r in original.OrderBy(r=>r.name).ThenBy(r=>r.transform.parent.name)){
            string parent=r.transform.parent.name;
            V p=r.bounds.center;
            if(r.name.StartsWith("Stalk_")&&parent.StartsWith("Prop_WeedPatch")){
                Change(r,null);
                p.y=0;p.x-=Sign(p.x)*.15f;
                street.Plant(p,14,.82f);
            }
            if(r.name=="DoorStep"&&p.z<140){
                Change(r,null);
                float s=Sign(p.x);
                for(int j=-1;j<=1;j++){
                    street.Cut(p+Z*j*.523f+X*s*.059f,new V(.794f,.185f,.512f),.032f,Marble(Var(ashlar,.091f)));
                    street.Cut(p+Z*j*.526f-X*s*.417f-Y*.043f,new V(.232f,.095f,.515f),.023f,Marble(Var(limestone,.09f)));
                }
                Contact(p,.95f,1.3f);
                V face=p+X*s*.207f;
                foreach(float h in new[]{.504f,1.447f}){
                    street.Cut(face+Y*h,new V(.054f,.087f,1.091f),.009f,Steel(iron));
                    for(int j=-2;j<=2;j++){
                        V loc=face+Y*h+Z*j*.218f;
                        street.Rod(loc,loc-X*s*.044f,.022f,.015f,Steel(gilt));
                    }
                }
                V knocker=face+Y*.908f+Z*.276f;
                street.Turn(knocker,-X*s,Steel(gilt),12,0,.097f,.037f,.085f,.046f,.0f);
                street.Hoop(knocker-X*s*.066f-Y*.072f,X,.073f,.014f,Steel(gilt),14);
            }
            if(r.name.StartsWith("Quoin_")&&p.z<141){
                Change(r,null);
                street.Cut(p,new V(.164f,.521f,r.bounds.size.z+.011f),.027f,Marble(Var(ashlar,.114f)));
            }
            if(parent.Contains("LaundryLine")&&r.name.StartsWith("Cloth_")){
                Change(r,null);
                float w=r.bounds.size.x,h=r.bounds.size.y;
                Color tone=Cloth(r.name.EndsWith("2")?russet:bone);
                V Draped(int j,int k){
                    float t=k/8f,x=j/16f;
                    return p+X*(x-.5f)*w+Y*((.5f-t)*h-.028f*Sin(x*16)*t)+Z*(.063f*Sin(x*21+t)+.141f*t*t+.029f*Cos(x*9));
                }
                for(int j=0;j<16;j++)for(int k=0;k<8;k++)
                    street.Face(Draped(j,k),Draped(j+1,k),Draped(j+1,k+1),k==7?Cloth(oak):tone,Draped(j,k+1));
                foreach(int i in new[]{1,15})street.Cut(Draped(i,0),new V(.037f,.136f,.043f),.007f,Wood(sepia));
            }
            if(parent=="Archive_Room"&&r.name.StartsWith("Shelf")){
                Change(r,null);p.y=0;
                V u=r.name=="Shelf_3"?X:Z,n=r.name=="Shelf_3"?-Z:X;
                Q rot=Q.LookRotation(n,Y);
                archive.Cut(p-n*.258f+Y*1.52f,new V(3.05f,3.04f,.068f),.014f,Wood(dark,true),rot);
                foreach(float offset in new[]{-1.48f,0,1.48f})archive.Cut(p+u*offset+Y*1.52f,new V(.093f,3.03f,.64f),.015f,Wood(oak,true),rot);
                for(int j=0;j<6;j++){
                    V rack=p+Y*(.164f+j*.542f);
                    archive.Cut(rack,new V(3.09f,.084f,.646f),.011f,Wood(sepia),rot);
                    if(j==5)continue;
                    foreach(int s in sides){
                        float x=.061f;
                        while(x<1.292f){
                            float w=R(.061f,.146f),h=R(.237f,.447f);
                            V center=rack+u*s*(x+w*.5f)+Y*(h*.5f+.042f)+n*R(-.094f,.026f);
                            Color leather=Cloth(Var(new[]{wine,oak,C(61,88,84),C(91,64,43)}[random.Next(4)],.28f));
                            archive.Block(center,new V(w,h,.392f),leather,rot);
                            foreach(int t in sides)archive.Block(center+Y*t*h*.32f+n*.198f,new V(w*.88f,.013f,.009f),Steel(gilt),rot);
                            x+=w+.008f;
                        }
                    }
                }
                archive.Cut(p+Y*2.997f,new V(3.18f,.18f,.744f),.028f,Wood(oak),rot);
            }
            if(parent=="Archive_Room"&&r.name=="Desk"){
                Change(r,null);p.y=0;
                for(int j=-2;j<=2;j++)archive.Cut(p+Z*j*.207f+Y*.762f,new V(2.28f,.099f,.204f),.014f,Wood(Var(sepia)));
                foreach(int s in sides)foreach(int t in sides)
                    archive.Turn(p+X*s*.91f+Z*t*.411f,Y,Wood(oak,true),9,0,.077f,.14f,.104f,.26f,.059f,.6f,.078f,.705f,.112f,.725f,.091f);
                for(int j=0;j<6;j++)archive.Cut(p+X*.638f+Y*(.856f+j*.059f),new V(.352f,.056f,.43f),.008f,Cloth(Var(wine)),Q.Euler(0,R(-8,8),0));
            }
            if(parent=="Orphanage_Yard"&&r.name.StartsWith("Toy_")){
                Change(r,null);
                p.y=.15f;
                yard.Turn(p,Y,Cloth(russet),14,-.146f,.025f,-.105f,.103f,-.047f,.139f,.037f,.142f,.104f,.105f,.149f,0);
                yard.Hoop(p,Y,.142f,.008f,Cloth(bone),16);
                yard.Hoop(p,X,.142f,.009f,Cloth(bone),16);
            }
            if(parent=="BurningGround_Mortal"&&r.name.StartsWith("Fence_Post_")){
                Change(r,null);p.y=0;
                yard.Turn(p,Y,Steel(iron),8,0,.137f,.16f,.134f,.21f,.081f,.335f,.067f,.83f,.055f,.94f,.121f,1.012f,.056f,1.17f,0);
                yard.Hoop(p+Y*.82f,Y,.072f,.016f,Steel(gilt),10);
            }
            if(parent=="BurningGround_Mortal"&&r.name=="Pyre_Pillar"){
                Change(r,null);
                yard.Turn(Z*159,Y,Wood(dark,true),13,.23f,.433f,.48f,.415f,1.41f,.317f,4.52f,.271f,6.17f,.209f,6.33f,.148f,6.4f,0);
                foreach(float h in new[]{.78f,1.25f,2.13f,2.2f,2.27f,4.38f,4.82f,5.91f})
                    yard.Hoop(Z*159+Y*h,Y,h<1.31f?.36f:h<3?.323f:h<5?.288f:.238f,h<1.4f?.048f:.031f,Steel(iron),16);
            }
            if(parent=="OldChurch_Ruins"&&r.name.StartsWith("Ruin_Wall_")){
                bool along=r.bounds.size.z>r.bounds.size.x;
                V u=along?Z:X;
                float w=along?r.bounds.size.z:r.bounds.size.x;
                int count=CeilToInt(w/.76f);float width=w/count;
                for(int j=0;j<count;j++){
                    V node=p+Y*(r.bounds.extents.y+.071f)+u*(width*(j+.5f)-w*.5f);
                    chapel.Cut(node,along?new V(.78f,.163f,width-.013f):new V(width-.013f,.163f,.78f),.034f,Marble(Var(ashlar)));
                    if(j%4==0)chapel.Vine(node+new V(-.4f*Sign(p.x),0,0),Z,-X*Sign(p.x),R(.46f,1.2f));
                }
            }
        }
        foreach(int s in sides){
            for(int j=0;j<13;j++){
                float z=146.5f+j*2.5f;
                if(j%2==0){
                    V p=X*s*13.9f+Z*z;
                    foreach(float y in new[]{.26f,5.76f,6.36f})
                        yard.Cut(p+Y*y,new V(1.43f,.292f,1.41f),.054f,Marble(limestone));
                    yard.Turn(p+Y*6.37f,Y,Marble(slate),8,0,.58f,.25f,.54f,.43f,.25f,.952f,0);
                }
            }
            foreach(float z in new[]{8.5f,20.0f}){
                V p=X*s*9.34f+Z*z;
                if(s==-1)continue;
                chapel.Plant(p-X*.62f,13,.83f);
            }
        }
        Contact(Z*159,2.3f,2.3f);
        street.Commit("Joinery");archive.Commit("Scriptorium");yard.Commit("Precinct");chapel.Commit("Coping");
    }
    static void Keepsakes()
    {
        // Use the existing pickup renderers, so pickups still vanish on collection and on reload.
        foreach(var r in original.Where(r=>r.name=="Visual"&&r.transform.parent.name.StartsWith("Item_")&&!r.transform.parent.name.Contains("seal_he")&&!r.transform.parent.name.Contains("seal_hell"))){
            var d=new Detail();string id=r.transform.parent.name;
            V p=V.zero;
            if(id=="Item_broken_statue"||id=="Item_saint_ashes"||id=="Item_prayer_tablet"){
                d.Turn(p,Y,Steel(gilt),10,-.16f,.115f,-.13f,.147f,-.079f,.09f,-.018f,.152f,.095f,.14f,.127f,.086f,.154f,.159f,.185f,.107f,.226f,.034f,.242f,0);
                d.Hoop(p+Y*.031f,Y,.151f,.014f,Finish(C(255,172,49),.66f),12);
                foreach(int s in sides)d.Hoop(p+X*s*.146f+Y*.037f,Z,.062f,.015f,Steel(gilt),10);
                if(id=="Item_broken_statue")r.transform.localPosition+=new V(-.753f,.09f,0);
            }else{
                d.Turn(p,X,Cloth(cream),12,-.224f,0,-.224f,.082f,.224f,.082f,.224f,0);
                d.Turn(p,X,Cloth(wine),12,-.05f,.093f,.05f,.093f);
                d.Turn(p-Z*.085f,-Z,Steel(gilt),8,0,.062f,.02f,.064f,.028f,0);
                foreach(int s in sides)d.Hoop(p+X*s*.205f,X,.08f,.013f,Steel(gilt),12);
            }
            var proxy=d.Bake("V2_"+id);
            var f=r.GetComponent<MeshFilter>();f.sharedMesh=proxy.GetComponent<MeshFilter>().sharedMesh;
            r.transform.localScale=V.one;
            PrefabUtility.RecordPrefabInstancePropertyModifications(f);PrefabUtility.RecordPrefabInstancePropertyModifications(r.transform);
            Change(r,craft);Object.DestroyImmediate(proxy);
        }
    }
    static void Grounding()
    {
        const int W=512,H=3072;
        var pixels=new Color32[W*H];
        for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(255,255,255,255);
        foreach(var c in contacts){
            int x0=RoundToInt((c.x+24)*W/48),y0=RoundToInt((c.y+8)*H/288);
            float rx=c.z*W/48,ry=c.w*H/288;
            for(int j=Max(0,FloorToInt(y0-ry));j<=Min(H-1,y0+ry);j++)
            for(int i=Max(0,FloorToInt(x0-rx));i<=Min(W-1,x0+rx);i++){
                float r=Pow((i-x0)/rx,2)+Pow((j-y0)/ry,2);
                float shade=1-.76f*(1-SmoothStep(0,1,Clamp01(r)));
                byte a=(byte)Min(pixels[j*W+i].r,255*shade);pixels[j*W+i]=new Color32(a,a,a,255);
            }
        }
        var t=new Texture2D(W,H,TextureFormat.R8,true,true);t.wrapMode=TextureWrapMode.Clamp;t.SetPixelData(pixels.Select(c=>c.r).ToArray(),0);t.Apply();
        var ao=Save(t,"V2_Contact.asset");
        foreach(string label in new[]{"Rainwashed","Sanctuary"}){
            var mat=AssetDatabase.LoadAssetAtPath<Material>(Dir+label+".mat");mat.SetTexture("_Contact",ao);EditorUtility.SetDirty(mat);
        }
    }
    public static void Refine()
    {
        // Legacy side-room prefabs applied the 202 m design origin twice.
        var sideRoom=GameObject.Find("Cathedral_SideRoom");
        if(sideRoom)foreach(Transform child in sideRoom.transform)
            if ((child.name.StartsWith("CeilBeam_")||child.name=="Pilaster_N") && child.position.z<40)
                Shift(child,child.position+V.forward*202f);
        if(GameObject.Find("Mortal • Atelier")){ReturnToAbbey();return;}
        random=new System.Random(4763);
        original=Object.FindObjectsOfType<MeshRenderer>().Where(r=>r.transform.parent).ToArray();
        root=new GameObject("Mortal • Atelier").transform;
        var mat=new Material(Shader.Find("ShengNv/MortalAtelier"));
        mat.SetTexture("_Grain",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"Lime.asset"));
        craft=Save(mat,"V2_Atelier.mat");
        contacts.Clear();
        Backdrop();Boundaries();Courtyard();Road();Fixtures();Keepsakes();Grounding();
        var cam=Camera.main.gameObject.AddComponent<MortalCameraClearance>();
        cam.subject=GameObject.FindWithTag("Player").transform;
        ReturnToAbbey();
        AssetDatabase.SaveAssets();
    }
 }
}
