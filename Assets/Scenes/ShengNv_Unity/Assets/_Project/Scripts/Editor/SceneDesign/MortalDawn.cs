using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using ShengNv.Core;
using ShengNv.Interaction;
using ShengNv.Rendering;
using V = UnityEngine.Vector3;
using Q = UnityEngine.Quaternion;
using static UnityEngine.Mathf;

namespace ShengNv.EditorTools
{
 // Editor-only modelling pass for 02_Mortal. A fixed seed keeps baked sections reproducible.
 public static partial class MortalDawn
 {
    const string Dir="Assets/_Project/Art/MortalDawn/";
    static readonly V X=V.right,Y=V.up,Z=V.forward;
    static readonly Color limestone=C(176,164,143), slate=C(93,100,103), oak=C(101,64,43),
      dark=C(53,45,42), bronze=C(192,134,59), cream=C(218,193,142), wine=C(131,44,37), moss=C(101,111,57);
    static Color C(int r,int g,int b)=>new Color32((byte)r,(byte)g,(byte)b,255);
    static System.Random random;
    static float R(float min,float max)=>Lerp(min,max,(float)random.NextDouble());
    static V Rad(float a)=>new V(Cos(a),0,Sin(a));
    static V Wheel(float a)=>new V(Cos(a),Sin(a),0);
    static Color Var(Color c,float spread=.15f)=>c*R(1-spread,1+spread);
    static Transform root;
    static Texture2D grain;
    static Material relief, rays, light;
    static MeshRenderer[] original;
    static readonly Dictionary<string,Material> palette=new Dictionary<string,Material>();
    static T Save<T>(T value,string name) where T: Object
    {
        string path=Dir+name;
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        value.name=System.IO.Path.GetFileNameWithoutExtension(name);
        if(!old){AssetDatabase.CreateAsset(value,path);return value;}
        EditorUtility.CopySerialized(value,old);
        EditorUtility.SetDirty(old);
        Object.DestroyImmediate(value);
        return old;
    }
    static void Materials()
    {
        palette.Clear();
        const int size=512;
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true);
        var pixels=new Color32[size*size];
        float Noise(float u,float v,int k,float s)
        {
            float Sample(float x,float y)=>PerlinNoise(s+x*k,71+y*k);
            float a=SmoothStep(0,1,u), b=SmoothStep(0,1,v);
            return Lerp(Lerp(Sample(u,v),Sample(u-1,v),a),Lerp(Sample(u,v-1),Sample(u-1,v-1),a),b);
        }
        for(int j=0;j<size;j++) for(int i=0;i<size;i++){
            float u=(float)i/size,v=(float)j/size;
            float a=Noise(u,v,4,43),b=Noise(u,v,12,101),c=Noise(u,v,37,22),d=Noise(u,v,90,56);
            pixels[i+j*size]=new Color(.5f+(a-.5f)*.76f+(b-.5f)*.48f+(c-.5f)*.33f+(d-.5f)*.21f,
               .5f+(b-.5f)*.65f+(d-.5f)*.68f+R(-.15f,.15f),c*.52f+d*.48f,1);
        }
        tex.SetPixels32(pixels);tex.anisoLevel=4;tex.Apply();
        grain=Save(tex,"Lime.asset");
        Material Make(string label,int id,Color col,float glow=0){
            var mat=new Material(Shader.Find("ShengNv/MortalDawn"));
            mat.SetColor("_Color",col);mat.SetFloat("_Kind",id);mat.SetFloat("_Glow",glow);mat.SetTexture("_Grain",grain);
            return Save(mat,label+".mat");
        }
        void Map(Material mat,string names){foreach(string n in names.Split(' '))palette[n]=mat;}
        relief=Make("Carving",0,Color.white);
        light=Make("Aureole",6,Color.white,2.4f);
        var shaft=new Material(Shader.Find("ShengNv/MortalRays"));shaft.SetTexture("_Grain",grain);rays=Save(shaft,"Daylight.mat");
        Map(Make("Rainwashed",1,C(145,140,132)),"ground_mortal");
        Map(Make("BlueLias",2,C(146,143,131)),"wall_ruin wall_mortal_stone wall_hell_stone orphanage_wall");
        Map(Make("HoneyStone",2,C(177,161,139)),"cathedral_warm_stone cathedral_interior_stone");
        Map(Make("CarvedLime",7,C(185,173,153)),"cathedral_warm_trim mortal_stone_trim cathedral_vault_plaster");
        Map(Make("Ochre",7,C(197,171,139)),"wall_mortal_plaster");
        Map(Make("Oak",4,C(97,63,46)),"wood_light wood_dark mortal_timber mortal_bark cathedral_wood");
        Map(Make("Cedar",4,C(132,75,46)),"mortal_door_wood");
        Map(Make("LeadGlass",5,C(255,235,193),1.85f),"stained_glass_cathedral stained_glass_white stained_glass_ruin");
        Map(Make("Amber",5,C(255,171,85),.92f),"window_mortal_lit");
        Map(Make("Smoke",5,C(125,149,156),.38f),"window_mortal_dim");
        Map(Make("Linen",7,C(189,156,111)),"cloth_light");
        Map(Make("Brocade",7,wine),"cloth_red");
        Map(Make("Brass",7,bronze,.09f),"cathedral_gold");
        Map(Make("Sanctuary",3,C(134,132,126)),"Pavement");
        Map(Make("Candle",7,C(255,188,100),1.9f),"mortal_lamp_glass");
    }
    sealed partial class Detail
    {
        readonly List<V> pos=new List<V>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> indices=new List<int>();
        public void Face(V a,V b,V c,Color tint,V? d=null)
        {
            int k=pos.Count;
            pos.Add(a);pos.Add(b);pos.Add(c);
            colors.Add(tint);colors.Add(tint);colors.Add(tint);
            uv.Add(Vector2.zero);uv.Add(Vector2.right);uv.Add(Vector2.one);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            if(d.HasValue){pos.Add(d.Value);colors.Add(tint);uv.Add(Vector2.up);indices.Add(k);indices.Add(k+2);indices.Add(k+3);}
        }
        public void Block(V p,V size,Color tint,Q? rotation=null)
        {
            Q q=rotation??Q.identity;
            V x=q*X*size.x*.5f,y=q*Y*size.y*.5f,z=q*Z*size.z*.5f;
            void Side(V a,V b,V t){Face(p+t-a-b,p+t+a-b,p+t+a+b,tint,p+t-a+b);}
            Side(x,y,z);Side(-x,y,-z);Side(z,x,y);Side(-z,x,-y);Side(y,z,x);Side(-y,z,-x);
        }
        public void Rod(V a,V b,float r,float end,Color tint,int count=7)
        {
            V dir=(b-a).normalized;
            V u=V.Cross(dir,Abs(dir.y)>.9f?X:Y).normalized, v=V.Cross(dir,u);
            V x=u;
            for(int j=1;j<=count;j++){
                float angle=2*PI*j/count;V y=Cos(angle)*u+Sin(angle)*v;
                Face(a+x*r,a+y*r,b+y*end,tint,b+x*end);
                if(end>.016f)Face(b,b+x*end,b+y*end,tint);
                x=y;
            }
        }
        public void Ring(V p,float r,float w,Color tint,int count=32,float aspect=1){
            V Rim(float a)=>p+new V(r*Cos(a),r*aspect*Sin(a),0);
            for(int k=0;k<count;k++)Rod(Rim(k*2*PI/count),Rim((k+1)*2*PI/count),w,w,tint,5);
        }
        public void Arch(V p,float radius,float height,float width,Color tint,int count=14){
            V At(float t,float w)=>p+new V(Cos(t)*(radius+w),Sin(t)*(height+w),0);
            for(int j=0;j<count;j++){
                float a=j*PI/count+.002f,b=(j+1)*PI/count-.002f;
                V e=At(a,0), f=At(b,0),g=At(a,width),h=At(b,width);
                V depth=Z*width*R(.7f,1.3f);
                Face(e,f,h,Var(tint,.09f),g); Face(e,e+depth,f+depth,tint*.78f,f);
                Face(g,h,h+depth,tint,g+depth);Face(f,f+depth,h+depth,tint,h);
            }
        }
        public GameObject Bake(string label,Material material=null,Transform parent=null)
        {
            var go=new GameObject(label);go.transform.SetParent(parent?parent:root,false);
            var mesh=new Mesh();
            if(pos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(pos);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
            go.AddComponent<MeshFilter>().sharedMesh=Save(mesh,label+".asset");
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material?material:relief;
            renderer.shadowCastingMode=material?ShadowCastingMode.Off:ShadowCastingMode.On;
            renderer.receiveShadows=!material;
            return go;
        }
    }
    static void Change(MeshRenderer r,Material mat)
    {
        if(mat==null) r.enabled=false;else r.sharedMaterial=mat;
        PrefabUtility.RecordPrefabInstancePropertyModifications(r);
    }
    static void Shift(Transform t,V pos,float scaleX=1)
    {
        t.position=pos;V s=t.localScale;s.x*=scaleX;t.localScale=s;
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }

    static void Vegetation()
    {
        int id=0;
        foreach(var t in Object.FindObjectsOfType<Transform>().Where(t=>t.name.StartsWith("Prop_MortalTree_")||t.name.StartsWith("Prop_DeadTree_A_")).OrderBy(t=>t.name)){
            var b=new Detail();V p=t.position;
            bool bare=t.name.Contains("DeadTree"),fir=t.name.Contains("Tree_B");
            foreach(var r in t.GetComponentsInChildren<MeshRenderer>())Change(r,null);
            // Branch fans taper to individual sprays, with no opaque canopy primitives.
            V top=p+Y*(fir?7.8f:5.7f)+X*R(-.38f,.38f);
            for(int j=0;j<7;j++)b.Rod(p+Y*.64f,p+Rad(j*.9f)*R(.5f,1.1f),.16f,.028f,dark);
            b.Rod(p,top,.29f,.04f,oak,10);
            int branches=fir?45:16;
            for(int j=0;j<branches;j++){
                float h=j/(float)branches;
                V u=Rad(j*2.4f+R(-.36f,.36f)),v=V.Cross(Y,u);
                V a=V.Lerp(p,top,(fir?.21f:.33f)+h*(fir?.77f:.6f));
                V tip=a+u*(fir?1.84f*(1-h)+.18f:R(1.42f,2.52f)*(1-h*.64f))+Y*(fir?-.28f:R(1.1f,2.3f));
                V mid=V.Lerp(a,tip,.53f)+u*.22f;
                b.Rod(a,mid,fir?.058f:.115f,.047f,Var(oak));b.Rod(mid,tip,.054f,.012f,oak);
                for(int k=0;k<(fir?5:7);k++){
                    V from=V.Lerp(mid,tip,R(-.5f,1));
                    V to=from+v*R(-.68f,.68f)+Y*R(.12f,fir?.42f:1.04f)+u*R(.08f,.52f);
                    b.Rod(from,to,.032f,.005f,oak,4);
                    if(bare){
                        for(int q=0;q<4;q++) b.Rod(V.Lerp(from,to,R(.4f,1)),to+v*R(-.35f,.35f)+Y*R(.1f,.5f),.012f,.002f,dark,3);
                        continue;
                    }
                    Color leaf=fir?C(58,85,70):Color.Lerp(C(109,115,53),C(205,144,48),R(.06f,.94f));
                    for(int n=0;n<(fir?9:23);n++){
                        V loc=V.Lerp(from,to,R(.25f,1.26f))+Rad(R(0,6.28f))*R(.04f,.46f)+Y*R(-.26f,.26f);
                        V blade=(u+v*R(-.8f,.8f))*R(.14f,.38f)-Y*R(.02f,.35f);
                        V wide=(v+Y*R(-.55f,.55f))*R(.055f,.19f);
                        b.Face(loc-blade*.6f,loc-wide,loc+blade,Var(leaf,.34f),loc+wide);
                    }
                }
            }
            b.Bake("Grove"+id++);
        }
        foreach(var group in original.Where(r=>r.sharedMaterial && (r.name.StartsWith("Ivy_")||r.sharedMaterial.name=="grass"||r.name.StartsWith("Ruin_Rubble")||r.name.StartsWith("AshPile"))).GroupBy(r=>FloorToInt(r.bounds.center.z/30))){
            var b=new Detail();
            foreach(var r in group.OrderBy(r=>r.name)){
                V p=r.bounds.center, s=r.bounds.size;
                Change(r,null);
                if(r.name.StartsWith("Ivy_")){
                    for(int k=0;k<34;k++){
                        V a=p+Y*R(-.58f,.58f)*s.y+Z*R(-.31f,.31f)-X*Sign(p.x)*R(.06f,.22f);
                        V w=Z*R(.04f,.13f);
                        b.Face(a+Y*.07f,a+w,a-Y*R(.08f,.22f),Var(moss,.26f),a-w);
                    }
                }else if(r.name.StartsWith("AshPile")||r.name.StartsWith("Ruin_Rubble")){
                    for(int k=0;k<34;k++){
                        float scale=R(.05f,.32f);V a=p+V.Scale(new V(R(-.62f,.62f),-.45f,R(-.62f,.62f)),s);
                        b.Block(a+Y*scale*.26f,new V(scale*1.6f,scale*.86f,scale),Var(slate,.38f),Q.Euler(R(-23,23),R(-90,90),R(-21,21)));
                    }
                }else for(int k=0;k<(s.x>1?165:6);k++){
                    V a=new V(p.x+s.x*R(-.52f,.52f),.008f,p.z+s.z*R(-.5f,.5f));
                    V w=Rad(R(0,6.28f))*.022f;
                    b.Face(a-w,a+w,a+Y*R(.08f,.46f)+Rad(R(0,6.28f))*.14f,Var(C(148,130,68),.34f));
                }
            }
            b.Bake("Herbs"+group.Key);
        }
    }
    static void Village()
    {
        foreach(var group in original.Where(r=>r.sharedMaterial && (r.sharedMaterial.name=="mortal_door_wood"||r.name.StartsWith("Barrel_")||r.name=="Crate"||r.name=="Sack"||r.name.Contains("Win_")&&r.name.EndsWith("_Pane")&&r.bounds.center.z<140)).GroupBy(r=>FloorToInt(r.bounds.center.z/20))){
            var b=new Detail();
            foreach(var r in group.OrderBy(r=>r.transform.parent.name+r.name)){
                V p=r.bounds.center;float side=-Sign(p.x);V outwards=X*side;
                if(r.name=="Door"){
                    p+=outwards*.135f;
                    for(int j=-3;j<=3;j++) b.Block(p+Z*j*.156f,new V(.045f,1.82f,.15f),Var(oak));
                    foreach(float y in new[]{-.48f,.5f}){
                        b.Block(p+Y*y+outwards*.04f,new V(.055f,.082f,1.13f),dark);
                        for(int j=-2;j<=2;j++) b.Rod(p+Y*y+Z*j*.215f,p+Y*y+Z*j*.215f+outwards*.095f,.028f,.018f,bronze);
                    }
                    for(int k=-1;k<=1;k+=2){
                        for(int j=0;j<8;j++) b.Block(p+Z*k*.78f+Y*(j*.31f-.92f),new V(.29f,.297f,.22f),Var(limestone));
                        V a=p+Z*k*.82f+Y*1.43f;
                        b.Rod(a-Y*.46f,a+outwards*.65f,.06f,.06f,oak);
                    }
                    for(int k=-6;k<=6;k++)
                        b.Block(p+Y*1.55f+Z*k*.154f+outwards*.32f,new V(1.15f,.085f,.149f),Var(slate),Q.Euler(0,0,-side*14));
                    V arm=p+Y*2.05f+Z*1.26f;
                    b.Rod(arm-outwards*.3f,arm+outwards*1.04f,.038f,.04f,dark);
                    b.Rod(arm+Y*.56f-outwards*.17f,arm+outwards*.72f,.029f,.029f,dark);
                    V sign=arm+outwards*.59f-Y*.49f;
                    for(int i=-1;i<=1;i+=2)b.Rod(sign+X*i*.25f,sign+X*i*.25f+Y*.49f,.016f,.016f,dark);
                    b.Block(sign,new V(.79f,.63f,.085f),dark);
                    b.Block(sign-Z*.048f,new V(.72f,.56f,.024f),group.Key%2==0?wine:C(42,80,81));
                    b.Ring(sign-Z*.072f,.21f,.014f,bronze,16);
                    for(int k=0;k<8;k++) b.Rod(sign-Z*.08f,sign-Z*.08f+Wheel(PI*k/4)*(k%2==0?.18f:.12f),.027f,.005f,cream,4);
                }else if(r.name.StartsWith("Barrel_")){
                    Change(r,null);
                    float h=r.bounds.extents.y,rad=h*.70f;
                    for(int j=0;j<18;j++){
                        V n=Rad(PI*j/9);
                        for(int k=-1;k<=1;k+=2){
                            V q=p+n*rad*.938f+Y*k*h*.5f;
                            b.Block(q,new V(rad*.335f,h,.055f),Var(oak),Q.LookRotation(n+Y*k*.11f));
                        }
                    }
                    b.Rod(p+Y*(h-.05f),p+Y*h,rad*.86f,rad*.86f,Var(oak),18);
                }else if(r.name=="Crate"||r.name=="Sack"){
                    if(r.name=="Sack"){
                        Change(r,null);
                        b.Rod(p-Y*.236f,p,.21f,.27f,C(167,142,99),11);
                        b.Rod(p,p+Y*.27f,.27f,.052f,C(167,142,99),11);
                        b.Rod(p+Y*.27f,p+Y*.33f,.048f,.088f,oak,8);
                    }else for(int k=-1;k<=1;k+=2) {
                        b.Block(p+outwards*.47f+Y*k*.298f,new V(.07f,.1f,.93f),oak);
                        b.Block(p+outwards*.48f+Z*k*.39f,new V(.07f,.72f,.1f),oak);
                        b.Block(p+outwards*.49f,new V(.062f,.09f,.89f),oak,Q.Euler(k*34,0,0));
                    }
                }else{
                    p+=outwards*.08f;
                    for(int k=-1;k<=1;k+=2){
                        var loc=p+Z*k*.64f;
                        for(int j=-1;j<=1;j++) b.Block(loc+Z*j*.104f,new V(.085f,r.bounds.size.y,.097f),Var(group.Key%2==0?C(76,93,85):oak));
                        for(int j=-1;j<=1;j+=2)b.Block(loc+outwards*.062f+Y*j*.29f,new V(.05f,.055f,.33f),dark);
                    }
                }
            }
            b.Bake("Trade"+group.Key);
        }
        var lane=new Detail();
        for(int s=-1;s<=1;s+=2) for(int j=0;j<114;j++){
            float z=40.44f+j*.877f;
            if(z>77&&z<91||s<0&&Abs(z-114.5f)<1.75f) continue;
            lane.Block(new V(s*2.77f,.018f,z),new V(.245f,R(.054f,.087f),.863f),Var(limestone));
            if(j%7==2) for(int k=0;k<9;k++)lane.Block(new V(s*2.55f,.012f,z+k*.047f),new V(.18f,.024f,.024f),dark);
        }
        for(int j=0;j<1550;j++){
            V a=new V((R(0,1)<.5f?-1:1)*R(1.72f,3.8f),R(.009f,.019f),R(41,140));
            V u=Rad(R(0,6.28f))*.064f, v=V.Cross(Y,u)*.5f;
            lane.Face(a-u,a+v,a+u,Var(C(169,101,39),.38f),a-v);
        }
        lane.Bake("Gutters");
    }

    static void Rose(Detail d,Detail glass,V p,float r)
    {
        d.Ring(p,r,.075f*r,limestone,48);
        d.Ring(p-Z*.04f,r*.91f,.025f*r,bronze,48);
        d.Ring(p,r*.28f,.03f*r,bronze);
        d.Ring(p,r*.17f,.024f*r,limestone);
        for(int i=0;i<16;i++){
            float angle=i*PI/8;
            V a=Wheel(angle),w=Wheel(angle+PI*.5f);
            V q=p+a*r*.59f;
            V Pt(float t)=>q+a*(.305f*r*Cos(t))+w*(r*.106f*Sin(t));
            for(int j=0;j<12;j++){
                V s=Pt(j*PI/6),e=Pt((j+1)*PI/6);
                d.Rod(s-Z*.15f,e-Z*.15f,r*.014f,r*.014f,bronze,4);
                glass.Face(q-Z*.15f,s-Z*.15f,e-Z*.15f,i%2==0?C(63,143,195):C(211,106,38));
            }
            d.Rod(p+a*r*.18f,p+a*r*.27f,.046f,.024f,cream);
            glass.Face(p-Z*.15f,p+a*r*.16f-Z*.15f,p+Wheel(angle+PI/8)*r*.16f-Z*.15f,cream);
            d.Face(p+Z*.071f,p+a*r+Z*.071f,p+Wheel(angle+PI/8)*r+Z*.071f,dark);
        }
    }
    static void Banner(Detail d,V a,float width,float height)
    {
        d.Rod(a-X*width*.7f,a+X*width*.7f,.053f,.053f,bronze);
        V At(int i,int j){
            float x=i/16f-.5f,t=j/9f;
            return a+X*x*width-Y*(t*(height-Abs(x)*.95f))-
                Z*(.08f+.105f*Sin(x*21+t*2)+t*.13f*Sin(t*6+x*5));
        }
        for(int i=0;i<16;i++)for(int j=0;j<9;j++)
            d.Face(At(i,j),At(i+1,j),At(i+1,j+1),i==1||i==14||j==8||((i==7||i==8)&&j>1&&j<7)||(j==3&&i>=5&&i<=10)?bronze:wine,At(i,j+1));
    }
    static void Architecture()
    {
        var ruins=new Detail();var glass=new Detail();
        foreach(int s in new[]{-1,1}){
            foreach(float z in new[]{6.4f,15.2f,24f,29.8f}){
                V p=new V(4.58f*s,0,z);float h=z==29.8f?5.4f:R(2.7f,5.4f);
                ruins.Block(p+Y*.24f,new V(1.43f,.48f,1.43f),slate);
                for(int j=0;j<CeilToInt(h/.48f);j++){
                    V low=p+Y*(.48f+j*.48f);
                    ruins.Rod(low,low+Y*.466f,.57f,.57f,Var(limestone),10);
                    if(j%4==0)ruins.Rod(low,low+Y*.1f,.635f,.625f,slate,10);
                }
                V cap=p+Y*(.48f+Ceil(h/.48f)*.48f);
                ruins.Block(cap,new V(1.39f,.32f,1.39f),limestone);
                if(z<29){
                    for(int j=0;j<(s>0?4:6);j++){
                        float a=(j+.5f)*.128f;
                        V q=cap+Y*(4.68f*Sin(a)+.11f)-X*s*(4.6f*(1-Cos(a)));
                        ruins.Block(q,new V(.94f,.584f,1.08f),Var(limestone),Q.Euler(0,0,s*a*Rad2Deg));
                    }
                }
                for(int j=0;j<24;j++){
                    float k=R(.075f,.35f);
                    ruins.Block(p+Rad(R(0,6.28f))*R(.71f,1.51f)+Y*k*.2f,new V(k,k*.8f,k*1.45f),Var(slate,.39f),Q.Euler(R(-18,18),R(-90,90),R(-36,36)));
                }
            }
        }
        ruins.Arch(new V(0,6.25f,29.21f),4.09f,4.36f,.93f,limestone,23);
        ruins.Arch(new V(0,6.25f,29.13f),3.94f,4.21f,.17f,slate,25);
        for(int i=0;i<16;i++){
            V a=new V(0,6.21f,29.89f)+Wheel(i*PI/16)*4.22f;
            V b=new V(0,6.21f,29.89f)+Wheel((i+1)*PI/16)*4.22f;
            ruins.Face(a,b,b-Y*.34f,slate,a-Y*.34f);
        }
        Rose(ruins,glass,new V(0,8.28f,29.02f),1.78f);
        foreach(int s in new[]{-1,1})ruins.Rod(new V(1.58f*s,8.81f,29.08f),new V(3.38f*s,8.81f,29.39f),.09f,.14f,limestone);
        ruins.Bake("Abbey");glass.Bake("AbbeyGlass",light);
        var facade=new Detail();glass=new Detail();
        foreach(int s in new[]{-1,1}){
            foreach(float x in new[]{4.64f,5.13f,5.62f,8.29f,11.44f}){
                V p=new V(s*x,0,216.84f);float h=x<6?5.62f:10.8f;
                facade.Rod(p,p+Y*h,.24f,.235f,limestone,12);
                foreach(float y in new[]{.12f,.58f,h-.34f,h})facade.Rod(p+Y*y,p+Y*(y+.17f),.34f,.34f,bronze,10);
                if(x>6)facade.Rod(p+Y*h,p+Y*(h+2.6f),.53f,.016f,slate,8);
            }
            Banner(facade,new V(7.05f*s,9.34f,216.52f),1.52f,6.6f);
        }
        for(int j=0;j<4;j++)facade.Arch(new V(0,5.62f,216.21f-j*.08f),4.4f+j*.4f,4.5f+j*.26f,.38f,j%2==0?limestone:slate,25);
        Rose(facade,glass,new V(0,8.06f,216.63f),1.89f);
        facade.Bake("WestFront");glass.Bake("WestGlass",light);
        var nave=new Detail();glass=new Detail();
        Rose(nave,glass,new V(0,14.48f,265.35f),2.67f);
        for(int j=0;j<5;j++){
            float z=231+j*7;
            foreach(int s in new[]{-1,1}){
                V p=new V(s*5.5f,0,z);
                for(int k=0;k<8;k++){
                    V foot=p+Rad(k*PI/4)*.515f;
                    nave.Rod(foot+Y*.75f,foot+Y*10.15f,.085f,.085f,limestone,6);
                    nave.Rod(foot+Y*9.55f,foot+Y*10.08f,.106f,.18f,bronze,6);
                }
                if(j%2==1)Banner(nave,p+Y*9.4f-Z*.85f,1.42f,5.6f);
            }
            nave.Arch(new V(0,10.05f,z-.18f),5.03f,7.16f,.34f,limestone,29);
            nave.Arch(new V(0,10.05f,z-.21f),4.96f,7.08f,.09f,bronze,29);
        }
        nave.Bake("Triforium");glass.Bake("ApseGlass",light);
        var yard=new Detail();
        for(int j=0;j<8;j++){
            V a=Z*159+Rad(j*PI/4)*4.6f,b=Z*159+Rad((j+1)*PI/4)*4.6f;
            if(j==1||j==2||j==5||j==6)continue;
            for(int k=0;k<27;k++){
                float t=k/26f;
                V q=V.Lerp(a,b,t)+Y*(.91f-1.42f*t*(1-t));
                yard.Rod(q,q+(b-a)*.046f,.025f,.025f,dark,5);
            }
        }
        for(int j=0;j<46;j++){
            float a=R(0,2*PI);
            V p=Z*159+Rad(a)*R(.5f,1.53f)+Y*.32f;
            yard.Rod(p,V.Lerp(p,Z*159,.7f)+Y*R(.31f,1.24f),.09f,.056f,Var(dark),6);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                V p=new V(s*13.9f,0,146.5f+j*5);
                yard.Block(p+Y*3,new V(1.12f,6.2f,1.17f),slate);
                yard.Block(p+Y*6.2f,new V(1.37f,.25f,1.53f),limestone);
            }
            Banner(yard,new V(6.6f*s,5.8f,173.76f),1.58f,4.1f);
        }
        yard.Bake("PyreCourt");
        var home=new Detail();
        for(int j=0;j<6;j++)home.Block(new V(-7.75f+j*1.72f,3.54f,189.84f),new V(.17f,7.08f,.2f),oak);
        foreach(float y in new[]{.42f,3.56f,6.78f})home.Block(new V(-3.5f,y,189.82f),new V(9.25f,.2f,.21f),oak);
        for(int j=0;j<18;j++) home.Block(new V(-8.23f+j*.556f,7.58f,194),new V(.546f,.15f,9.85f),Var(slate),Q.Euler(-14,0,0));
        home.Arch(new V(-1.5f,2.1f,189.61f),.78f,.84f,.22f,limestone);
        for(int i=-1;i<=1;i+=2)home.Block(new V(-1.5f+i*.88f,1.05f,189.74f),new V(.2f,2.1f,.25f),limestone);
        foreach(var r in original.Where(r=>r.name=="Table"||r.name.StartsWith("Stool_"))){
            if(r.transform.parent.name!="Orphanage_Yard")continue;
            Change(r,null); V p=r.bounds.center, s=r.bounds.size;
            home.Block(p+Y*(s.y*.5f-.05f),new V(s.x,.1f,s.z),oak);
            foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})home.Block(p+X*x*s.x*.38f+Z*z*s.z*.38f,new V(.068f,s.y,.068f),oak);
        }
        home.Bake("Hospice");
    }


    static void Dress()
    {
        int index=0;
        foreach(var r in original.OrderBy(r=>r.name).ThenBy(r=>r.transform.parent.name)){
            string label=r.transform.parent.name;
            bool extra=r.name.StartsWith("Prop_ReliefQueue")||r.name.StartsWith("Prop_GuardPost");
            bool principal=label.StartsWith("NPC_")||label.StartsWith("Boss_");
            if(principal&& (r.name=="Marker"||r.name=="Head")){
                r.transform.localScale*=r.name=="Marker"?.56f:.001f;
                PrefabUtility.RecordPrefabInstancePropertyModifications(r.transform);
            }
            if(!(extra||principal&&r.name=="Body"))continue;
            var d=new Detail();
            bool bishop=label=="Boss_bishop",saint=label=="Boss_saint";
            bool guard=r.name.StartsWith("Prop_Guard");
            Color robe=bishop||guard?wine:saint?C(195,209,211):extra?Var(C(105,107,93),.27f):C(86,65,57);
            Color trim=bishop||saint||guard?bronze:Var(C(159,133,98));
            float height=extra?R(1.54f,1.81f):bishop?2.36f:saint?2.17f:1.84f;
            V At(float x,float y,float z)=>new V(x,y,z)*(height/1.82f);
            V Flute(int j,float y,float width,float depth){
                float a=j*PI/12;
                float k=j%2==0?1.07f:.96f;
                return At(Cos(a)*width*k,y,Sin(a)*depth*k);
            }
            for(int j=0;j<24;j++){
                void Band(float y,float z,float a,float b,Color tint){
                    d.Face(Flute(j,y,a,a*.77f),Flute(j,z,b,b*.77f),Flute(j+1,z,b,b*.77f),tint,Flute(j+1,y,a,a*.77f));
                }
                Band(.045f,.095f,.38f,.37f,trim);Band(.095f,.94f,.37f,.223f,robe);
                Band(.94f,1.03f,.23f,.23f,dark);Band(1.03f,1.36f,.225f,.295f,robe);
                Band(1.36f,1.48f,.3f,.14f,trim);
                Band(1.44f,1.7f,.214f,.166f,robe);Band(1.7f,1.83f,.166f,.022f,robe);
            }
            d.Rod(At(0,1.59f,-.1f),At(0,1.59f,-.19f),.132f,.096f,dark,10);
            foreach(int s in new[]{-1,1}){
                V shoulder=At(s*.25f,1.345f,0),elbow=At(s*.36f,1.03f,-.087f),hand=At(s*.071f,1.1f,-.25f);
                d.Rod(shoulder,elbow,.121f,.103f,robe);
                d.Rod(elbow,hand,.102f,.083f,robe);
                d.Rod(hand,hand-X*.059f*s,.062f,.044f,trim);
                d.Rod(At(s*.165f,1.46f,-.118f),At(s*.064f,1.17f,-.216f),.02f,.02f,trim,5);
            }
            d.Block(At(0,1.145f,-.221f),new V(.074f,.074f,.048f),bronze,Q.Euler(0,0,45));
            if(bishop||guard){
                d.Rod(At(.415f,0,-.17f),At(.415f,1.88f,-.17f),.025f,.021f,bronze);
                d.Ring(At(.415f,1.84f,-.17f),.121f,.02f,bronze,14);
                d.Rod(At(0,1.71f,0),At(0,1.94f,0),.182f,.075f,bronze,8);
            }
            // Keep each interactive mesh on its original renderer so availability and save restoration still work.
            var temp=d.Bake("Mantle"+index++);
            var mf=r.GetComponent<MeshFilter>();
            mf.sharedMesh=temp.GetComponent<MeshFilter>().sharedMesh;
            PrefabUtility.RecordPrefabInstancePropertyModifications(mf);
            Object.DestroyImmediate(temp);
            if(extra){
                // The queue uses box colliders. Preserve their size and pivot independently of the visible figures.
                var go=new GameObject("Pilgrim");
                go.transform.SetParent(root);V p=r.transform.position;go.transform.position=new V(p.x,0,p.z);
                go.transform.rotation=Q.Euler(0,guard?-90:R(128,176),0);
                go.AddComponent<MeshFilter>().sharedMesh=mf.sharedMesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=relief;Change(r,null);
            }else{
                r.transform.localPosition=V.zero;r.transform.localScale=V.one;
                r.transform.localRotation=Q.Euler(0,label=="NPC_baker"?-67:label=="NPC_flagmaker"?67:0,0);
                PrefabUtility.RecordPrefabInstancePropertyModifications(r.transform);
                Change(r,relief);
            }
        }
        var d2=new Detail();
        foreach(var r in original.Where(r=>r.name.StartsWith("Ruin_Pew"))){
            Change(r,null);V p=r.bounds.center;
            for(int s=-1;s<=1;s+=2){
                d2.Block(p+X*s*.93f,new V(.105f,.4f,.55f),oak);
                d2.Block(p+X*s*.93f+Y*.27f-Z*.27f,new V(.105f,.92f,.08f),dark);
            }
            for(int i=0;i<3;i++)d2.Block(p+Y*.227f+Z*(i-1)*.178f,new V(2.42f,.076f,.172f),Var(oak));
            for(int i=0;i<3;i++)d2.Block(p+Y*(.37f+i*.155f)-Z*.27f,new V(i==2?1.96f:2.41f,.137f,.082f),Var(oak),Q.Euler(0,0,i==2?-3:0));
        }
        d2.Bake("Remnants");
    }
    static void Gate()
    {
        var portal=Object.FindObjectOfType<PortalTrigger>();
        var gate=portal.gameObject.AddComponent<MortalSealGate>();
        var box=portal.GetComponent<BoxCollider>();
        box.size=new V(3.2f,3.8f,2.4f);
        box.center=new V(0,1.9f,-.5f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(box);
        foreach(var r in original.Where(r=>r.transform.parent.name=="Cathedral_Nave" &&
            ((r.name.StartsWith("Altar")&&r.name!="AltarStep"&&r.name!="Altar_Platform")||r.name.StartsWith("Candle")))){
            V p=r.transform.position;
            Shift(r.transform,new V(-2.87f+.62f*p.x,p.y,p.z),.62f);
        }
        var heaven=GameObject.Find("Item_seal_heaven");
        Shift(heaven.transform,new V(-2.87f,1.95f,261.72f));
        gate.lostSeal=LevelLayout.SpawnInteractable(portal.transform.parent,"Item_seal_hell",new V(3.18f,1.67f,262.1f));
        gate.bishop=GameObject.Find("Boss_bishop");gate.saint=GameObject.Find("Boss_saint");
        var d=new Detail();
        V pedestal=new V(3.18f,.3f,262.1f);
        d.Rod(pedestal,pedestal+Y,.57f,.37f,limestone,10);
        d.Rod(pedestal+Y*.88f,pedestal+Y*1.04f,.6f,.63f,bronze,10);
        foreach(int s in new[]{-1,1}){
            V center=new V(s*1.33f,4.35f,265.12f);
            for(int j=0;j<3;j++){
                float x=(.33f+j*.97f)*s;
                d.Block(new V(x,4.99f,265.43f),new V(.138f,9.82f,.24f),bronze);
                for(int k=0;k<15;k++)d.Rod(new V(x,.55f+k*.618f,265.28f),new V(x,.55f+k*.618f,265.18f),.048f,.022f,cream);
            }
            d.Arch(new V(1.44f*s,6.12f,265.2f),1.16f,2.42f,.16f,bronze);
            d.Ring(center,1.13f,.106f,bronze);
            d.Ring(center,.91f,.058f,cream);
            var rune=new Detail();
            rune.Ring(center-Z*.11f,.77f,.045f,s<0?C(248,89,29):C(114,219,255));
            for(int j=0;j<12;j++){
                V a=Wheel(j*PI/6),w=Wheel((j+1)*PI/6);
                d.Rod(center+a*1.08f,center+a*1.31f,.09f,.008f,bronze);
                rune.Face(center+a*.62f,center+(a+w)*.123f,center+w*.62f,s<0?C(254,103,23):C(83,187,248),center-Z*.14f);
            }
            GameObject sigil=rune.Bake(s<0?"EmberSeal":"SkySeal",light);
            sigil.SetActive(false);
            if(s<0)gate.hellGlyph=sigil;else gate.heavenGlyph=sigil;
        }
        d.Bake("Reliquary");
        var line=new Detail();
        line.Block(new V(0,4.85f,265.12f),new V(.155f,9.7f,.06f),cream);
        for(int j=0;j<36;j++){
            float z=260+j*.146f;
            for(int s=-1;s<=1;s+=2){
                V p=new V(.93f*s,z<264?.314f:.022f,z);
                line.Block(p,new V(.052f,.014f,.14f),bronze);
                if(j%4==0)line.Block(p-X*s*.12f,new V(.09f,.012f,.09f),cream,Q.Euler(0,45,0));
            }
        }
        gate.passage=line.Bake("Threshold",light);
        var child=new GameObject("GateLight");child.transform.SetParent(gate.passage.transform);child.transform.position=new V(0,2.3f,264.5f);
        var glow=child.AddComponent<Light>();glow.type=LightType.Point;glow.color=C(255,195,102);glow.range=7;glow.intensity=2;
        gate.passage.SetActive(false);
    }
    static void Illumination()
    {
        var atmo=AssetDatabase.LoadAssetAtPath<ShengNv.Data.AtmosphereDef>("Assets/_Project/Data/Atmosphere/Atmo_Mortal.asset");
        atmo.ambientColor=C(109,120,139);atmo.fogColor=C(173,184,194);atmo.fogDensity=.0037f;
        EditorUtility.SetDirty(atmo);
        var sky=atmo.skybox;
        sky.SetColor("_ZenithColor",C(65,107,149));sky.SetColor("_MidColor",C(117,154,179));
        sky.SetColor("_HorizonColor",C(202,204,194));sky.SetColor("_CloudDark",C(113,131,150));
        sky.SetColor("_SunColor",C(255,226,172));sky.SetColor("_GlowColor",C(255,208,139));
        sky.SetFloat("_CloudCover",.53f);sky.SetFloat("_CloudContrast",2.3f);
        V sun=new V(.39f,.64f,.78f).normalized;sky.SetVector("_SunDir",sun);
        EditorUtility.SetDirty(sky);ShengNv.Level.LevelContext.ApplyAtmosphere(atmo);
        var lights=Object.FindObjectsOfType<Light>();
        foreach(var l in lights){
            if(l.type==LightType.Directional){
                if(l.shadows!=LightShadows.None){
                    l.transform.rotation=Q.LookRotation(-sun);l.color=C(255,225,182);l.intensity=1.43f;
                    l.shadows=LightShadows.Soft;l.shadowStrength=.91f;l.shadowBias=.032f;l.shadowNormalBias=.28f;
                    RenderSettings.sun=l;
                }else{l.intensity=.23f;l.color=C(152,186,228);}
            }else if(l.name.StartsWith("L_Lamp")){l.range=6.5f;l.intensity=.31f;l.renderMode=LightRenderMode.ForceVertex;}
            else if(l.name=="L_AltarCandles")l.transform.position=new V(-2.87f,2.9f,262.46f);
        }
        var post=Object.FindObjectOfType<CinematicPost>();
        post.threshold=.9f;post.intensity=.42f;post.iterations=4;post.saturation=1.05f;
        post.exposure=1.04f;post.contrast=1.085f;post.vignette=.27f;post.tint=new Color(1.025f,1,.985f);
        var shaft=new Detail();
        void Beam(V p,V end,float size,float intensity,Color color){
            color.a=intensity;
            V axis=(end-p).normalized;
            V side=V.Cross(axis,Z).normalized;V cross=V.Cross(axis,side);
            for(int j=0;j<3;j++){
                V d=(side*Cos(j*PI/3)+cross*Sin(j*PI/3))*size;
                shaft.Face(p-d,p+d,end+d*1.8f,color,end-d*1.8f);
            }
        }
        foreach(float z in new[]{234.5f,241.5f,248.5f,255.5f,262.4f}){
            V p=new V(7.85f,14.7f,z);
            Beam(p,new V(-3,-.6f,z-5.3f),1.42f,.22f,C(255,224,173));
            Beam(p-Y*.61f,new V(-3,-.6f,z-5.3f),.27f,.12f,C(195,218,255));
        }
        Beam(new V(0,14.54f,265.31f),new V(-3,0,247),2.02f,.15f,C(255,204,154));
        shaft.Bake("NaveLight",rays);
        shaft=new Detail();
        foreach(float z in new[]{12.4f,22.7f,30,53.42f,66,79.7f,92,115,137,156,182,214}){
            V p=new V(3.68f,9.1f,z);
            Beam(p,p-sun*17,1.75f,.15f,C(255,223,160));
            Beam(p-X*.55f,p-X*.55f-sun*17,.39f,.1f,C(255,230,167));
        }
        shaft.Bake("StreetLight",rays);
    }
    public static void Apply()
    {
        if(GameObject.Find("Mortal • First Light")) { Refine(); return; }
        random=new System.Random(2187);
        root=new GameObject("Mortal • First Light").transform;
        original=Object.FindObjectsOfType<MeshRenderer>();
        Materials();Vegetation();Village();Architecture();Dress();Gate();Illumination();
        foreach(var r in original){
            if(!r.enabled||!r.sharedMaterial)continue;
            string key=r.sharedMaterial.name;
            if(r.name.StartsWith("Floor")&&r.bounds.center.z>215)key="Pavement";
            if(r.name=="Ruin_StainedGlass_N"||r.name.StartsWith("Ruin_Beam")||r.name=="Puddle"||
                r.name.StartsWith("SealSocket")||r.name.StartsWith("Rose")&&r.transform.parent.name=="Cathedral_Nave"||
                r.name.StartsWith("Chain_")||r.name.StartsWith("DampStain")||r.name=="Ruin_StainedGlass_E")Change(r,null);
            else if(palette.TryGetValue(key,out var mat))Change(r,mat);
        }
        Refine();
        AssetDatabase.SaveAssets();
    }
 }
}
